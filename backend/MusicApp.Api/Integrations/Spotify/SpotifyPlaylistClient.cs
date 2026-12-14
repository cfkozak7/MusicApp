using System.Net.Http.Headers;
using System.Text.Json;

namespace MusicApp.Api.Integrations.Spotify;

public sealed class SpotifyPlaylistClient : ISpotifyPlaylistClient
{
    private const string SpotifyApiBaseUrl = "https://api.spotify.com/v1";

    private readonly HttpClient _httpClient;
    private readonly ISpotifyAccessTokenProvider _accessTokenProvider;

    public SpotifyPlaylistClient(
        HttpClient httpClient,
        ISpotifyAccessTokenProvider accessTokenProvider)
    {
        _httpClient = httpClient;
        _accessTokenProvider = accessTokenProvider;
    }

    public async Task<SpotifyPlaylistPage> GetCurrentUserPlaylistsAsync(
        int limit = 20,
        int offset = 0,
        CancellationToken cancellationToken = default)
    {
        if (limit is < 1 or > 50)
        {
            throw new ArgumentOutOfRangeException(
                nameof(limit),
                "Spotify playlist page size must be between 1 and 50.");
        }

        if (offset < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(offset),
                "Spotify playlist offset cannot be negative.");
        }

        var accessToken = await _accessTokenProvider
            .GetValidAccessTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"{SpotifyApiBaseUrl}/me/playlists?limit={limit}&offset={offset}");

        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            accessToken);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Spotify playlist request failed with status {(int)response.StatusCode}: {responseBody}");
        }

        return JsonSerializer.Deserialize<SpotifyPlaylistPage>(responseBody)
            ?? throw new HttpRequestException(
                "Spotify returned an empty playlist response.");
    }

    public async Task<SpotifyPlaylistItemsPage> GetPlaylistItemsAsync(
        string playlistId,
        int limit = 20,
        int offset = 0,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(playlistId))
        {
            throw new ArgumentException(
                "A Spotify playlist ID is required.",
                nameof(playlistId));
        }

        if (limit is < 1 or > 50)
        {
            throw new ArgumentOutOfRangeException(
                nameof(limit),
                "Spotify playlist item page size must be between 1 and 50.");
        }

        if (offset < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(offset),
                "Spotify playlist item offset cannot be negative.");
        }

        var accessToken = await _accessTokenProvider
            .GetValidAccessTokenAsync(cancellationToken);

        var escapedPlaylistId = Uri.EscapeDataString(playlistId);
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"{SpotifyApiBaseUrl}/playlists/{escapedPlaylistId}/items?limit={limit}&offset={offset}");

        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            accessToken);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Spotify playlist item request failed with status {(int)response.StatusCode}: {responseBody}");
        }

        return JsonSerializer.Deserialize<SpotifyPlaylistItemsPage>(responseBody)
            ?? throw new HttpRequestException(
                "Spotify returned an empty playlist item response.");
    }
}
