namespace MusicApp.Api.Integrations.Spotify;

public interface ISpotifyTokenService
{
    Task<SpotifyToken> ExchangeCodeAsync(
        string authorizationCode,
        CancellationToken cancellationToken = default);

    Task<SpotifyToken> RefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken = default);
}
