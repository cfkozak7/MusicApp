using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MusicApp.Api.DTOs;
using MusicApp.Api.Integrations.Spotify;

namespace MusicApp.Api.Tests;

public sealed class SpotifyPlaylistEndpointTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public SpotifyPlaylistEndpointTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_playlists_uses_the_current_items_total_field()
    {
        using var testFactory = _factory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<ISpotifyPlaylistClient>();
                services.AddSingleton<ISpotifyPlaylistClient, FakeSpotifyPlaylistClient>();
            }));
        using var client = testFactory.CreateClient();

        var playlists = await client.GetFromJsonAsync<List<SpotifyPlaylistResponse>>(
            "/api/spotify/playlists");

        Assert.NotNull(playlists);
        var playlist = Assert.Single(playlists);
        Assert.Equal("spotify-playlist-1", playlist.SpotifyId);
        Assert.Equal(42, playlist.TrackCount);
    }

    private sealed class FakeSpotifyPlaylistClient : ISpotifyPlaylistClient
    {
        public Task<SpotifyPlaylistPage> GetCurrentUserPlaylistsAsync(
            int limit = 20,
            int offset = 0,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(new SpotifyPlaylistPage
            {
                Items =
                [
                    new SpotifyPlaylist
                    {
                        Id = "spotify-playlist-1",
                        Name = "Current Spotify Playlist",
                        Items = new SpotifyPlaylistTrackSummary { Total = 42 }
                    }
                ]
            });
        }

        public Task<SpotifyPlaylistItemsPage> GetPlaylistItemsAsync(
            string playlistId,
            int limit = 20,
            int offset = 0,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }
    }
}
