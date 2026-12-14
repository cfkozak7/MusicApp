namespace MusicApp.Api.Integrations.Spotify;

public sealed class SpotifyAccessTokenProvider : ISpotifyAccessTokenProvider
{
    private const int RefreshSafetyWindowSeconds = 5 * 60;

    private readonly SpotifyTokenStore _tokenStore;
    private readonly ISpotifyTokenService _tokenService;

    public SpotifyAccessTokenProvider(
        SpotifyTokenStore tokenStore,
        ISpotifyTokenService tokenService)
    {
        _tokenStore = tokenStore;
        _tokenService = tokenService;
    }

    public async Task<string> GetValidAccessTokenAsync(
        CancellationToken cancellationToken = default)
    {
        var storedToken = await _tokenStore.GetAsync(cancellationToken);

        if (storedToken is null)
        {
            throw new InvalidOperationException(
                "Spotify is not connected.");
        }

        if (storedToken.ExpiresIn > RefreshSafetyWindowSeconds)
        {
            return storedToken.AccessToken;
        }

        if (string.IsNullOrWhiteSpace(storedToken.RefreshToken))
        {
            throw new InvalidOperationException(
                "The Spotify connection has no refresh token.");
        }

        var refreshedToken = await _tokenService.RefreshTokenAsync(
            storedToken.RefreshToken,
            cancellationToken);

        await _tokenStore.SaveAsync(refreshedToken, cancellationToken);

        return refreshedToken.AccessToken;
    }
}
