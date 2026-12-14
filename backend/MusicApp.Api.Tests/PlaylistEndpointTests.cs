using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using MusicApp.Api.Data;
using MusicApp.Api.DTOs;
using MusicApp.Api.Models;

namespace MusicApp.Api.Tests;

public sealed class PlaylistEndpointTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public PlaylistEndpointTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Getting_playlists_returns_saved_playlists()
    {
        _factory.ResetDatabase();

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider.GetRequiredService<MusicAppContext>();
            database.Playlists.Add(new Playlist { Id = 1, Name = "Favorites" });
            await database.SaveChangesAsync();
        }

        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/playlists");
        var playlists = await response.Content.ReadFromJsonAsync<List<PlaylistDto>>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(playlists);
        Assert.Single(playlists);
        Assert.Equal("Favorites", playlists[0].Name);
    }

    [Fact]
    public async Task Getting_missing_playlist_returns_not_found()
    {
        _factory.ResetDatabase();

        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/playlists/99");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Creating_playlist_returns_created_playlist()
    {
        _factory.ResetDatabase();
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/playlists",
            new Playlist { Name = "Road Trip" });
        var createdPlaylist = await response.Content.ReadFromJsonAsync<PlaylistDto>();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(createdPlaylist);
        Assert.NotEqual(0, createdPlaylist.Id);
        Assert.Equal("Road Trip", createdPlaylist.Name);
    }

    [Fact]
    public async Task Updating_playlist_returns_updated_playlist()
    {
        _factory.ResetDatabase();

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider.GetRequiredService<MusicAppContext>();
            database.Playlists.Add(new Playlist { Id = 1, Name = "Old Name" });
            await database.SaveChangesAsync();
        }

        using var client = _factory.CreateClient();

        var response = await client.PutAsJsonAsync(
            "/api/playlists/1",
            new Playlist { Name = "New Name" });
        var updatedPlaylist = await response.Content.ReadFromJsonAsync<PlaylistDto>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(updatedPlaylist);
        Assert.Equal("New Name", updatedPlaylist.Name);
    }

    [Fact]
    public async Task Deleting_playlist_removes_it()
    {
        _factory.ResetDatabase();

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider.GetRequiredService<MusicAppContext>();
            database.Playlists.Add(new Playlist { Id = 1, Name = "Playlist" });
            await database.SaveChangesAsync();
        }

        using var client = _factory.CreateClient();

        var deleteResponse = await client.DeleteAsync("/api/playlists/1");
        var getResponse = await client.GetAsync("/api/playlists/1");

        Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}
