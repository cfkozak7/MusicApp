using MusicApp.Api.Models;
using Microsoft.EntityFrameworkCore;
using MusicApp.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<MusicAppContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("MusicApp")));

var app = builder.Build();

// Song endpoints
app.MapGet("/api/songs", async (MusicAppContext dbContext) =>
{
    return await dbContext.Songs.ToListAsync();
});

app.MapGet("/api/songs/{id}", async (int id, MusicAppContext dbContext) =>
{
    var song = await dbContext.Songs.FindAsync(id);
    return song is not null ? Results.Ok(song) : Results.NotFound();
});

app.MapPost("/api/songs", async (Song newSong, MusicAppContext dbContext) =>
{
    newSong.Id = 0;

    dbContext.Songs.Add(newSong);
    await dbContext.SaveChangesAsync();


    return Results.Created($"/api/songs/{newSong.Id}", newSong);
});

app.MapPut("/api/songs/{id}", async (int id, Song updatedSong, MusicAppContext dbContext) =>
{
    var song = await dbContext.Songs.FindAsync(id);

    if (song == null)
    {
        return Results.NotFound();
    }

    song.Title = updatedSong.Title;
    song.Artist = updatedSong.Artist;
    song.Album = updatedSong.Album;
    song.Duration = updatedSong.Duration;

    await dbContext.SaveChangesAsync();

    return Results.Ok(song);
});

app.MapDelete("/api/songs/{id}", async (int id, MusicAppContext dbContext) =>
{
    var song = await dbContext.Songs.FindAsync(id);
    if (song == null)
    {
        return Results.NotFound();
    }

    dbContext.Songs.Remove(song);
    await dbContext.SaveChangesAsync();

    return Results.Ok(song);
});

// Playlist endpoints
app.MapGet("/api/playlists", async (MusicAppContext dbContext) =>
{
    return await dbContext.Playlists.ToListAsync();
});

app.MapGet("/api/playlists/{id}", async (int id, MusicAppContext dbContext) =>
{
    var playlist = await dbContext.Playlists.FindAsync(id);
    return playlist is not null ? Results.Ok(playlist) : Results.NotFound();
});

app.MapPost("/api/playlists", async (Playlist newPlaylist, MusicAppContext dbContext) =>
{
    newPlaylist.Id = 0;

    dbContext.Playlists.Add(newPlaylist);
    await dbContext.SaveChangesAsync();

    return Results.Created($"/api/playlists/{newPlaylist.Id}", newPlaylist);
});

app.MapPut("/api/playlists/{id}", async (int id, Playlist updatedPlaylist, MusicAppContext dbContext) =>
{
    var playlist = await dbContext.Playlists.FindAsync(id);

    if (playlist == null)
    {
        return Results.NotFound();
    }

    playlist.Name = updatedPlaylist.Name;

    await dbContext.SaveChangesAsync();

    return Results.Ok(playlist);
});

app.MapDelete("/api/playlists/{id}", async (int id, MusicAppContext dbContext) =>
{
    var playlist = await dbContext.Playlists.FindAsync(id);
    if (playlist == null)
    {
        return Results.NotFound();
    }

    dbContext.Playlists.Remove(playlist);
    await dbContext.SaveChangesAsync();

    return Results.Ok(playlist);
});

// PlaylistSong endpoints
app.MapGet("/api/playlists/{playlistId}/songs", async (int playlistId, MusicAppContext dbContext) =>
{
    var playlist = await dbContext.Playlists
        .Include(p => p.PlaylistSongs)
        .ThenInclude(ps => ps.Song)
        .FirstOrDefaultAsync(p => p.Id == playlistId);

    if (playlist == null)
    {
        return Results.NotFound();
    }

    var songs = playlist.PlaylistSongs.Select(ps => new
    {
        ps.Song.Id,
        ps.Song.Title,
        ps.Song.Artist,
        ps.Song.Album,
        ps.Song.Duration,
        ps.Position
    }).OrderBy(s => s.Position).ToList();

    return Results.Ok(songs);
});

app.MapGet("/api/playlists/{playlistId}/songs/{songId}", async (int playlistId, int songId, MusicAppContext dbContext) =>
{
    var playlistSong = await dbContext.PlaylistSongs
        .Include(ps => ps.Song)
        .FirstOrDefaultAsync(ps => ps.PlaylistId == playlistId && ps.SongId == songId);

    if (playlistSong == null)
    {
        return Results.NotFound();
    }

    var song = new
    {
        playlistSong.Song.Id,
        playlistSong.Song.Title,
        playlistSong.Song.Artist,
        playlistSong.Song.Album,
        playlistSong.Song.Duration,
        playlistSong.Position
    };

    return Results.Ok(song);
});

app.MapPost("/api/playlists/{playlistId}/songs/{songId}", async (int playlistId, int songId, MusicAppContext dbContext) =>
{
    var playlist = await dbContext.Playlists.FindAsync(playlistId);
    var song = await dbContext.Songs.FindAsync(songId);

    if (playlist == null || song == null)
    {
        return Results.NotFound();
    }

    var alreadyExists = await dbContext.PlaylistSongs
    .AnyAsync(ps =>
        ps.PlaylistId == playlistId &&
        ps.SongId == songId);
    
    if (alreadyExists)
    {
        return Results.Conflict("The song is already in the playlist.");
    }

    var playlistSong = new PlaylistSong
    {
        PlaylistId = playlistId,
        SongId = songId,
        Position = (await dbContext.PlaylistSongs.Where(ps => ps.PlaylistId == playlistId).MaxAsync(ps => (int?)ps.Position) + 1) ?? 0
    };

    dbContext.PlaylistSongs.Add(playlistSong);
    await dbContext.SaveChangesAsync();

    return Results.Created($"/api/playlists/{playlistId}/songs/{songId}", playlistSong);
});

app.MapPut("/api/playlists/{playlistId}/songs/{songId}", async (int playlistId, int songId, PlaylistSong updatedPlaylistSong, MusicAppContext dbContext) =>
{
    var playlistSong = await dbContext.PlaylistSongs
        .FirstOrDefaultAsync(ps => ps.PlaylistId == playlistId && ps.SongId == songId);

    if (playlistSong == null)
    {
        return Results.NotFound();
    }

    playlistSong.Position = updatedPlaylistSong.Position;

    await dbContext.SaveChangesAsync();

    return Results.Ok(playlistSong);
});

app.MapDelete("/api/playlists/{playlistId}/songs/{songId}", async (int playlistId, int songId, MusicAppContext dbContext) =>
{
    var playlistSong = await dbContext.PlaylistSongs
        .FirstOrDefaultAsync(ps => ps.PlaylistId == playlistId && ps.SongId == songId);

    if (playlistSong == null)
    {
        return Results.NotFound();
    }

    dbContext.PlaylistSongs.Remove(playlistSong);
    await dbContext.SaveChangesAsync();

    return Results.Ok(playlistSong);
});

app.Run();