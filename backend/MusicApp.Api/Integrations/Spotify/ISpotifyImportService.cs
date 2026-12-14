namespace MusicApp.Api.Integrations.Spotify;

public interface ISpotifyImportService
{
    Task<SpotifyImportResult> ImportPlaylistAsync(
        string spotifyPlaylistId,
        CancellationToken cancellationToken = default);
}
