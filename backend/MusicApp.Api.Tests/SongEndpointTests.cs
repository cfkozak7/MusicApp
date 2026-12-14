using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using MusicApp.Api.Data;
using MusicApp.Api.DTOs;
using MusicApp.Api.Models;

namespace MusicApp.Api.Tests;

public sealed class SongEndpointTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public SongEndpointTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Getting_songs_returns_saved_songs()
    {
        _factory.ResetDatabase();

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider.GetRequiredService<MusicAppContext>();
            database.Songs.Add(new Song { Id = 1, Title = "Test Song", Artists = "Test Artist", Duration = 180 });
            await database.SaveChangesAsync();
        }

        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/songs");
        var songs = await response.Content.ReadFromJsonAsync<List<SongDto>>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(songs);
        Assert.Single(songs);
        Assert.Equal("Test Song", songs[0].Title);
    }

    [Fact]
    public async Task Getting_missing_song_returns_not_found()
    {
        _factory.ResetDatabase();

        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/songs/99");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Creating_song_returns_created_song()
    {
        _factory.ResetDatabase();
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/songs",
            new Song { Title = "New Song", Artists = "New Artist", Album = "New Album", Duration = 200 });
        var createdSong = await response.Content.ReadFromJsonAsync<SongDto>();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(createdSong);
        Assert.NotEqual(0, createdSong.Id);
        Assert.Equal("New Song", createdSong.Title);
    }

    [Fact]
    public async Task Updating_song_returns_updated_song()
    {
        _factory.ResetDatabase();

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider.GetRequiredService<MusicAppContext>();
            database.Songs.Add(new Song { Id = 1, Title = "Old Title", Artists = "Artist", Duration = 180 });
            await database.SaveChangesAsync();
        }

        using var client = _factory.CreateClient();

        var response = await client.PutAsJsonAsync(
            "/api/songs/1",
            new Song { Title = "New Title", Artists = "Artist", Duration = 210 });
        var updatedSong = await response.Content.ReadFromJsonAsync<SongDto>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(updatedSong);
        Assert.Equal("New Title", updatedSong.Title);
        Assert.Equal(210, updatedSong.Duration);
    }

    [Fact]
    public async Task Deleting_song_removes_it()
    {
        _factory.ResetDatabase();

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider.GetRequiredService<MusicAppContext>();
            database.Songs.Add(new Song { Id = 1, Title = "Song", Artists = "Artist", Duration = 180 });
            await database.SaveChangesAsync();
        }

        using var client = _factory.CreateClient();

        var deleteResponse = await client.DeleteAsync("/api/songs/1");
        var getResponse = await client.GetAsync("/api/songs/1");

        Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}
