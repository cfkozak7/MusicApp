using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MusicApp.Api.Data;
using MusicApp.Api.DTOs;
using MusicApp.Api.Integrations.Spotify;

namespace MusicApp.Api.Tests;

public sealed class SpotifyImportTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public SpotifyImportTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Import_creates_local_playlist_songs_and_is_idempotent()
    {
        _factory.ResetDatabase();

        using var testFactory = _factory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<ISpotifyPlaylistClient>();
                services.AddSingleton<ISpotifyPlaylistClient, FakeSpotifyPlaylistClient>();
            }));
        using var client = testFactory.CreateClient();

        var firstResponse = await client.PostAsync(
            "/api/spotify/import/playlists/spotify-playlist-1",
            content: null);
        var firstResult = await firstResponse.Content.ReadFromJsonAsync<SpotifyImportResponse>();

        var secondResponse = await client.PostAsync(
            "/api/spotify/import/playlists/spotify-playlist-1",
            content: null);
        var secondResult = await secondResponse.Content.ReadFromJsonAsync<SpotifyImportResponse>();

        using var scope = testFactory.Services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<MusicAppContext>();
        var playlist = await database.Playlists
            .Include(localPlaylist => localPlaylist.PlaylistSongs)
            .SingleAsync();
        var song = await database.Songs.SingleAsync();

        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, secondResponse.StatusCode);
        Assert.NotNull(firstResult);
        Assert.NotNull(secondResult);
        Assert.Equal("Imported Mix", firstResult.PlaylistName);
        Assert.Equal(1, firstResult.ImportedItemCount);
        Assert.Equal(1, firstResult.SkippedItemCount);
        Assert.Equal(0, secondResult.ImportedItemCount);
        Assert.Equal("spotify-playlist-1", playlist.SpotifyId);
        Assert.Equal("Imported Mix", playlist.Name);
        Assert.Equal("spotify-track-1", song.SpotifyId);
        Assert.Equal("Example Song", song.Title);
        Assert.Equal("Example Artist", song.Artists);
        Assert.Equal(201, song.Duration);
        Assert.Single(playlist.PlaylistSongs);
    }

    private sealed class FakeSpotifyPlaylistClient : ISpotifyPlaylistClient
    {
        public Task<SpotifyPlaylistPage> GetCurrentUserPlaylistsAsync(
            int limit = 20,
            int offset = 0,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new SpotifyPlaylistPage
            {
                Items =
                [
                    new SpotifyPlaylist
                    {
                        Id = "spotify-playlist-1",
                        Name = "Imported Mix",
                        Images = [new SpotifyImage { Url = "https://example.com/playlist.jpg" }]
                    }
                ],
                Next = null
            });
        }

        public Task<SpotifyPlaylistItemsPage> GetPlaylistItemsAsync(
            string playlistId,
            int limit = 20,
            int offset = 0,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new SpotifyPlaylistItemsPage
            {
                Items =
                [
                    new SpotifyPlaylistItem
                    {
                        Item = new SpotifyTrack
                        {
                            Id = "spotify-track-1",
                            Type = "track",
                            Name = "Example Song",
                            DurationMilliseconds = 201000,
                            Artists = [new SpotifyArtist { Name = "Example Artist" }]
                        }
                    },
                    new SpotifyPlaylistItem
                    {
                        IsLocal = true,
                        Item = new SpotifyTrack
                        {
                            Id = "local-track",
                            Type = "track",
                            Name = "Local Song"
                        }
                    }
                ],
                Next = null
            });
        }
    }
}
