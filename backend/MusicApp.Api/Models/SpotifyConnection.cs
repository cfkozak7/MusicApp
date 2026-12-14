namespace MusicApp.Api.Models;

public class SpotifyConnection
{
    public int Id { get; set; }
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTimeOffset AccessTokenExpiresAt { get; set; }
    public string Scope { get; set; } = string.Empty;
}
