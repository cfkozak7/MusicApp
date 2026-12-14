using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;
using MusicApp.Api.Data;
using MusicApp.Api.DTOs;
using MusicApp.Api.Models;

namespace MusicApp.Api.Tests;

public sealed class PlaylistSongTests : IClassFixture<CustomWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly CustomWebApplicationFactory _factory;

    public PlaylistSongTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Adding_song_to_playlist_returns_created_with_position_one()
    {
        _factory.ResetDatabase();

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider.GetRequiredService<MusicAppContext>();
            database.Playlists.Add(new Playlist { Id = 1, Name = "Favorites" });
            database.Songs.Add(new Song
            {
                Id = 2,
                Title = "First Song",
                Artists = "Test Artist",
                Album = "Test Album",
                Duration = 180
            });
            await database.SaveChangesAsync();
        }

        using var client = _factory.CreateClient();

        var response = await client.PostAsync("/api/playlists/1/songs/2", content: null);
        var createdSong = await response.Content.ReadFromJsonAsync<SongInPlaylistDto>();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(createdSong);
        Assert.Equal(2, createdSong.Id);
        Assert.Equal(1, createdSong.Position);
    }

    [Fact]
    public async Task Adding_same_song_twice_returns_conflict()
    {
        _factory.ResetDatabase();

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider.GetRequiredService<MusicAppContext>();
            database.Playlists.Add(new Playlist { Id = 1, Name = "Favorites" });
            database.Songs.Add(new Song
            {
                Id = 2,
                Title = "First Song",
                Artists = "Test Artist",
                Album = "Test Album",
                Duration = 180
            });
            await database.SaveChangesAsync();
        }

        using var client = _factory.CreateClient();

        var firstResponse = await client.PostAsync("/api/playlists/1/songs/2", content: null);
        var secondResponse = await client.PostAsync("/api/playlists/1/songs/2", content: null);

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
    }

    [Fact]
    public async Task Adding_two_songs_assigns_positions_one_and_two()
    {
        _factory.ResetDatabase();

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider.GetRequiredService<MusicAppContext>();
            database.Playlists.Add(new Playlist { Id = 1, Name = "Favorites" });
            database.Songs.AddRange(
                new Song { Id = 2, Title = "First Song", Artists = "Artist One", Duration = 180 },
                new Song { Id = 3, Title = "Second Song", Artists = "Artist Two", Duration = 210 });
            await database.SaveChangesAsync();
        }

        using var client = _factory.CreateClient();

        var firstResponse = await client.PostAsync("/api/playlists/1/songs/2", content: null);
        var secondResponse = await client.PostAsync("/api/playlists/1/songs/3", content: null);
        var firstSong = await firstResponse.Content.ReadFromJsonAsync<SongInPlaylistDto>();
        var secondSong = await secondResponse.Content.ReadFromJsonAsync<SongInPlaylistDto>();

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Created, secondResponse.StatusCode);
        Assert.NotNull(firstSong);
        Assert.NotNull(secondSong);
        Assert.Equal(1, firstSong.Position);
        Assert.Equal(2, secondSong.Position);
    }

    [Fact]
    public async Task Adding_song_to_missing_playlist_returns_not_found()
    {
        _factory.ResetDatabase();

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider.GetRequiredService<MusicAppContext>();
            database.Songs.Add(new Song { Id = 2, Title = "First Song", Artists = "Test Artist", Duration = 180 });
            await database.SaveChangesAsync();
        }

        using var client = _factory.CreateClient();

        var response = await client.PostAsync("/api/playlists/99/songs/2", content: null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Adding_missing_song_returns_not_found()
    {
        _factory.ResetDatabase();

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider.GetRequiredService<MusicAppContext>();
            database.Playlists.Add(new Playlist { Id = 1, Name = "Favorites" });
            await database.SaveChangesAsync();
        }

        using var client = _factory.CreateClient();

        var response = await client.PostAsync("/api/playlists/1/songs/99", content: null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Getting_playlist_songs_returns_them_in_position_order()
    {
        _factory.ResetDatabase();

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider.GetRequiredService<MusicAppContext>();
            database.Playlists.Add(new Playlist { Id = 1, Name = "Favorites" });
            database.Songs.AddRange(
                new Song { Id = 2, Title = "First Song", Artists = "Artist One", Duration = 180 },
                new Song { Id = 3, Title = "Second Song", Artists = "Artist Two", Duration = 210 });
            await database.SaveChangesAsync();
        }

        using var client = _factory.CreateClient();
        await client.PostAsync("/api/playlists/1/songs/2", content: null);
        await client.PostAsync("/api/playlists/1/songs/3", content: null);

        var response = await client.GetAsync("/api/playlists/1/songs");
        var songs = await response.Content.ReadFromJsonAsync<List<SongInPlaylistDto>>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(songs);
        Assert.Collection(
            songs,
            first =>
            {
                Assert.Equal(2, first.Id);
                Assert.Equal(1, first.Position);
            },
            second =>
            {
                Assert.Equal(3, second.Id);
                Assert.Equal(2, second.Position);
            });
    }

    [Fact]
    public async Task Updating_playlist_song_changes_its_position()
    {
        _factory.ResetDatabase();

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider.GetRequiredService<MusicAppContext>();
            database.Playlists.Add(new Playlist { Id = 1, Name = "Favorites" });
            database.Songs.Add(new Song { Id = 2, Title = "First Song", Artists = "Test Artist", Duration = 180 });
            await database.SaveChangesAsync();
        }

        using var client = _factory.CreateClient();
        await client.PostAsync("/api/playlists/1/songs/2", content: null);

        var response = await client.PutAsJsonAsync(
            "/api/playlists/1/songs/2",
            new PlaylistSong { Position = 5 });
        var updatedSong = await response.Content.ReadFromJsonAsync<SongInPlaylistDto>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(updatedSong);
        Assert.Equal(5, updatedSong.Position);
    }

    [Fact]
    public async Task Assigning_playlist_song_tier_persists_and_returns_the_tier()
    {
        _factory.ResetDatabase();

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider.GetRequiredService<MusicAppContext>();
            database.Playlists.Add(new Playlist { Id = 1, Name = "Favorites" });
            database.Songs.Add(new Song
            {
                Id = 2,
                Title = "First Song",
                Artists = "Test Artist",
                Duration = 180
            });
            await database.SaveChangesAsync();
        }

        using var client = _factory.CreateClient();
        await client.PostAsync("/api/playlists/1/songs/2", content: null);

        var response = await client.PutAsJsonAsync(
            "/api/playlists/1/songs/2/tier",
            new UpdateSongTierRequest(SongTier.A),
            JsonOptions);
        var updatedSong = await response.Content.ReadFromJsonAsync<SongInPlaylistDto>(JsonOptions);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(updatedSong);
        Assert.Equal(SongTier.A, updatedSong.Tier);
    }

    [Fact]
    public async Task Clearing_playlist_song_tier_removes_the_tier()
    {
        _factory.ResetDatabase();

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider.GetRequiredService<MusicAppContext>();
            database.Playlists.Add(new Playlist { Id = 1, Name = "Favorites" });
            database.Songs.Add(new Song
            {
                Id = 2,
                Title = "First Song",
                Artists = "Test Artist",
                Duration = 180
            });
            await database.SaveChangesAsync();
        }

        using var client = _factory.CreateClient();
        await client.PostAsync("/api/playlists/1/songs/2", content: null);
        await client.PutAsJsonAsync(
            "/api/playlists/1/songs/2/tier",
            new UpdateSongTierRequest(SongTier.S),
            JsonOptions);

        var response = await client.DeleteAsync("/api/playlists/1/songs/2/tier");
        var updatedSong = await response.Content.ReadFromJsonAsync<SongInPlaylistDto>(JsonOptions);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(updatedSong);
        Assert.Null(updatedSong.Tier);
    }

    [Fact]
    public async Task Deleting_playlist_song_removes_it_from_playlist()
    {
        _factory.ResetDatabase();

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider.GetRequiredService<MusicAppContext>();
            database.Playlists.Add(new Playlist { Id = 1, Name = "Favorites" });
            database.Songs.Add(new Song { Id = 2, Title = "First Song", Artists = "Test Artist", Duration = 180 });
            await database.SaveChangesAsync();
        }

        using var client = _factory.CreateClient();
        await client.PostAsync("/api/playlists/1/songs/2", content: null);

        var deleteResponse = await client.DeleteAsync("/api/playlists/1/songs/2");
        var getResponse = await client.GetAsync("/api/playlists/1/songs");
        var songs = await getResponse.Content.ReadFromJsonAsync<List<SongInPlaylistDto>>();

        Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        Assert.NotNull(songs);
        Assert.Empty(songs);
    }

    [Fact]
    public async Task Deleting_missing_playlist_song_returns_not_found()
    {
        _factory.ResetDatabase();

        using var client = _factory.CreateClient();

        var response = await client.DeleteAsync("/api/playlists/1/songs/2");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
