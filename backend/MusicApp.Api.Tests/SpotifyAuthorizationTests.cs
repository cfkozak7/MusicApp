using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MusicApp.Api.Configuration;
using MusicApp.Api.Integrations.Spotify;

namespace MusicApp.Api.Tests;

public sealed class SpotifyAuthorizationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public SpotifyAuthorizationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Login_redirects_to_spotify_with_required_parameters()
    {
        using var client = _factory
            .WithWebHostBuilder(builder => builder.ConfigureServices(services =>
            {
                services.PostConfigure<SpotifyOptions>(options =>
                {
                    options.ClientId = "test-client-id";
                    options.RedirectUri = "http://127.0.0.1:5260/api/spotify/callback";
                    options.Scopes = ["playlist-read-private"];
                });
            }))
            .CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        var response = await client.GetAsync("/api/spotify/login");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.Equal("accounts.spotify.com", response.Headers.Location.Host);

        var query = QueryHelpers.ParseQuery(response.Headers.Location.Query);

        Assert.Equal("code", query["response_type"]);
        Assert.Equal("test-client-id", query["client_id"]);
        Assert.Equal("playlist-read-private", query["scope"]);
        Assert.Equal(
            "http://127.0.0.1:5260/api/spotify/callback",
            query["redirect_uri"]);
        Assert.False(string.IsNullOrWhiteSpace(query["state"]));
    }

    [Fact]
    public async Task Callback_accepts_a_valid_state_and_code()
    {
        using var testFactory = _factory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<ISpotifyTokenService>();
                services.AddSingleton<ISpotifyTokenService, FakeSpotifyTokenService>();
            }));

        var stateStore = testFactory.Services.GetRequiredService<SpotifyAuthorizationStateStore>();
        var state = stateStore.Create();
        using var client = testFactory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        var response = await client.GetAsync(
            $"/api/spotify/callback?code=test-code&state={Uri.EscapeDataString(state)}");
        using var scope = testFactory.Services.CreateScope();
        var tokenStore = scope.ServiceProvider.GetRequiredService<SpotifyTokenStore>();
        var storedToken = await tokenStore.GetAsync();

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(
            "http://localhost:5173/playlists?spotify=connected",
            response.Headers.Location?.ToString());
        Assert.NotNull(storedToken);
    }

    [Fact]
    public async Task Callback_rejects_an_invalid_state()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync(
            "/api/spotify/callback?code=test-code&state=invalid-state");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private sealed class FakeSpotifyTokenService : ISpotifyTokenService
    {
        public Task<SpotifyToken> ExchangeCodeAsync(
            string authorizationCode,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new SpotifyToken(
                "test-access-token",
                "test-refresh-token",
                3600,
                "playlist-read-private"));
        }

        public Task<SpotifyToken> RefreshTokenAsync(
            string refreshToken,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException(
                "The authorization tests do not exercise token refresh.");
        }
    }
}
