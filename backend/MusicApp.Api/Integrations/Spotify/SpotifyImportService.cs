using Microsoft.EntityFrameworkCore;
using MusicApp.Api.Data;
using MusicApp.Api.Models;

namespace MusicApp.Api.Integrations.Spotify;

public sealed class SpotifyImportService : ISpotifyImportService
{
    private const int PageSize = 50;

    private readonly MusicAppContext _database;
    private readonly ISpotifyPlaylistClient _playlistClient;

    public SpotifyImportService(
        MusicAppContext database,
        ISpotifyPlaylistClient playlistClient)
    {
        _database = database;
        _playlistClient = playlistClient;
    }

    public async Task<SpotifyImportResult> ImportPlaylistAsync(
        string spotifyPlaylistId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(spotifyPlaylistId))
        {
            throw new ArgumentException(
                "A Spotify playlist ID is required.",
                nameof(spotifyPlaylistId));
        }

        var spotifyPlaylist = await FindPlaylistAsync(
            spotifyPlaylistId,
            cancellationToken);

        if (spotifyPlaylist is null)
        {
            throw new KeyNotFoundException(
                "The Spotify playlist could not be found.");
        }

        var spotifyItems = await GetAllPlaylistItemsAsync(
            spotifyPlaylistId,
            cancellationToken);

        await using var transaction = await _database.Database.BeginTransactionAsync(
            cancellationToken);

        var localPlaylist = await _database.Playlists
            .SingleOrDefaultAsync(
                playlist => playlist.SpotifyId == spotifyPlaylist.Id,
                cancellationToken);

        if (localPlaylist is null)
        {
            localPlaylist = new Playlist
            {
                SpotifyId = spotifyPlaylist.Id,
                Name = spotifyPlaylist.Name,
                ArtworkUrl = spotifyPlaylist.Images.FirstOrDefault()?.Url
            };

            _database.Playlists.Add(localPlaylist);
            await _database.SaveChangesAsync(cancellationToken);
        }

        var trackIds = spotifyItems
            .Where(item => IsImportableTrack(item))
            .Select(item => item.Item!.Id!)
            .Distinct()
            .ToList();

        var existingSongs = await _database.Songs
            .Where(song => song.SpotifyId != null && trackIds.Contains(song.SpotifyId))
            .ToDictionaryAsync(song => song.SpotifyId!, cancellationToken);

        var existingSongIds = await _database.PlaylistSongs
            .Where(playlistSong => playlistSong.PlaylistId == localPlaylist.Id)
            .Select(playlistSong => playlistSong.SongId)
            .ToHashSetAsync(cancellationToken);

        var importedItemCount = 0;
        var skippedItemCount = 0;

        foreach (var playlistItem in spotifyItems.Select((item, index) => new { item, index }))
        {
            if (!IsImportableTrack(playlistItem.item))
            {
                skippedItemCount++;
                continue;
            }

            var spotifyTrack = playlistItem.item.Item!;
            var song = existingSongs.GetValueOrDefault(spotifyTrack.Id!);

            if (song is null)
            {
                song = new Song
                {
                    SpotifyId = spotifyTrack.Id,
                    Title = spotifyTrack.Name,
                    Artists = string.Join(", ", spotifyTrack.Artists.Select(artist => artist.Name)),
                    Album = spotifyTrack.Album?.Name,
                    ArtworkUrl = spotifyTrack.Album?.Images.FirstOrDefault()?.Url,
                    Duration = Math.Max(0, spotifyTrack.DurationMilliseconds / 1000)
                };

                _database.Songs.Add(song);
                existingSongs.Add(spotifyTrack.Id!, song);
                await _database.SaveChangesAsync(cancellationToken);
            }

            if (existingSongIds.Add(song.Id))
            {
                _database.PlaylistSongs.Add(new PlaylistSong
                {
                    PlaylistId = localPlaylist.Id,
                    SongId = song.Id,
                    Position = playlistItem.index + 1
                });

                importedItemCount++;
            }
        }

        await _database.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new SpotifyImportResult(
            localPlaylist.Id,
            localPlaylist.Name,
            importedItemCount,
            skippedItemCount);
    }

    private async Task<SpotifyPlaylist?> FindPlaylistAsync(
        string spotifyPlaylistId,
        CancellationToken cancellationToken)
    {
        for (var offset = 0; ; offset += PageSize)
        {
            var page = await _playlistClient.GetCurrentUserPlaylistsAsync(
                PageSize,
                offset,
                cancellationToken);

            var playlist = page.Items.FirstOrDefault(
                item => item.Id == spotifyPlaylistId);

            if (playlist is not null || page.Next is null || page.Items.Count == 0)
            {
                return playlist;
            }
        }
    }

    private async Task<List<SpotifyPlaylistItem>> GetAllPlaylistItemsAsync(
        string spotifyPlaylistId,
        CancellationToken cancellationToken)
    {
        var items = new List<SpotifyPlaylistItem>();

        for (var offset = 0; ; offset += PageSize)
        {
            var page = await _playlistClient.GetPlaylistItemsAsync(
                spotifyPlaylistId,
                PageSize,
                offset,
                cancellationToken);

            items.AddRange(page.Items);

            if (page.Next is null || page.Items.Count == 0)
            {
                return items;
            }
        }
    }

    private static bool IsImportableTrack(SpotifyPlaylistItem item)
    {
        return !item.IsLocal &&
               item.Item is not null &&
               item.Item.Type == "track" &&
               !string.IsNullOrWhiteSpace(item.Item.Id);
    }
}
