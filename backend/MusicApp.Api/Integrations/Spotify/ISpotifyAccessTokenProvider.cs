namespace MusicApp.Api.Integrations.Spotify;

public interface ISpotifyAccessTokenProvider
{
    Task<string> GetValidAccessTokenAsync(
        CancellationToken cancellationToken = default);
}
