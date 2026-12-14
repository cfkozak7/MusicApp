using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using MusicApp.Api.Configuration;

namespace MusicApp.Api.Integrations.Spotify;

public sealed class SpotifyTokenService : ISpotifyTokenService
{
    private readonly HttpClient _httpClient;
    private readonly SpotifyOptions _options;

    public SpotifyTokenService(
        HttpClient httpClient,
        IOptions<SpotifyOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<SpotifyToken> ExchangeCodeAsync(
        string authorizationCode,
        CancellationToken cancellationToken = default)
    {
        var credentials = Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{_options.ClientId}:{_options.ClientSecret}"));

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://accounts.spotify.com/api/token")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "authorization_code",
                ["code"] = authorizationCode,
                ["redirect_uri"] = _options.RedirectUri
            })
        };

        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Basic",
            credentials);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Spotify token exchange failed with status {(int)response.StatusCode}: {responseBody}");
        }

        var tokenResponse = JsonSerializer.Deserialize<SpotifyTokenResponse>(responseBody)
            ?? throw new HttpRequestException("Spotify returned an empty token response.");

        return new SpotifyToken(
            tokenResponse.AccessToken,
            tokenResponse.RefreshToken,
            tokenResponse.ExpiresIn,
            tokenResponse.Scope);
    }

    public async Task<SpotifyToken> RefreshTokenAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        var credentials = Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{_options.ClientId}:{_options.ClientSecret}"));

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://accounts.spotify.com/api/token")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["refresh_token"] = refreshToken
            })
        };

        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Basic",
            credentials);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Spotify token refresh failed with status {(int)response.StatusCode}: {responseBody}");
        }

        var tokenResponse = JsonSerializer.Deserialize<SpotifyTokenResponse>(responseBody)
            ?? throw new HttpRequestException("Spotify returned an empty token response.");

        return new SpotifyToken(
            tokenResponse.AccessToken,
            tokenResponse.RefreshToken,
            tokenResponse.ExpiresIn,
            tokenResponse.Scope);
    }

    private sealed class SpotifyTokenResponse
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; } = string.Empty;

        [JsonPropertyName("refresh_token")]
        public string? RefreshToken { get; set; }

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonPropertyName("scope")]
        public string Scope { get; set; } = string.Empty;
    }
}
