namespace MusicApp.Api.Integrations.Spotify;

public interface ISpotifyPlaylistClient
{
    Task<SpotifyPlaylistPage> GetCurrentUserPlaylistsAsync(
        int limit = 20,
        int offset = 0,
        CancellationToken cancellationToken = default);

    Task<SpotifyPlaylistItemsPage> GetPlaylistItemsAsync(
        string playlistId,
        int limit = 20,
        int offset = 0,
        CancellationToken cancellationToken = default);
}
