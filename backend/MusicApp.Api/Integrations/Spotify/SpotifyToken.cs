namespace MusicApp.Api.Integrations.Spotify;

public sealed record SpotifyToken(
    string AccessToken,
    string? RefreshToken,
    int ExpiresIn,
    string Scope);
