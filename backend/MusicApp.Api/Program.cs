using System.Text.Json.Serialization;
using MusicApp.Api.Models;
using Microsoft.EntityFrameworkCore;
using MusicApp.Api.Data;
using MusicApp.Api.DTOs;
using MusicApp.Api.Configuration;
using MusicApp.Api.Integrations.Spotify;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddDbContext<MusicAppContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("MusicApp")));

builder.Services.Configure<SpotifyOptions>(
    builder.Configuration.GetSection(SpotifyOptions.SectionName));
builder.Services.AddSingleton<SpotifyAuthorizationStateStore>();
builder.Services.AddHttpClient<ISpotifyTokenService, SpotifyTokenService>();
builder.Services.AddHttpClient<ISpotifyPlaylistClient, SpotifyPlaylistClient>();
builder.Services.AddScoped<SpotifyTokenStore>();
builder.Services.AddScoped<ISpotifyAccessTokenProvider, SpotifyAccessTokenProvider>();
builder.Services.AddScoped<ISpotifyImportService, SpotifyImportService>();

var app = builder.Build();

app.MapGet("/api/spotify/login", (
    IOptions<SpotifyOptions> options,
    SpotifyAuthorizationStateStore stateStore) =>
{
    var spotifyOptions = options.Value;

    if (string.IsNullOrWhiteSpace(spotifyOptions.ClientId) ||
        string.IsNullOrWhiteSpace(spotifyOptions.RedirectUri))
    {
        return Results.Problem(
            title: "Spotify is not configured",
            detail: "Set the Spotify client ID and redirect URI before connecting Spotify.",
            statusCode: StatusCodes.Status500InternalServerError);
    }

    var state = stateStore.Create();
    var authorizationUrl = QueryHelpers.AddQueryString(
        "https://accounts.spotify.com/authorize",
        new Dictionary<string, string?>
        {
            ["response_type"] = "code",
            ["client_id"] = spotifyOptions.ClientId,
            ["scope"] = string.Join(" ", spotifyOptions.Scopes),
            ["redirect_uri"] = spotifyOptions.RedirectUri,
            ["state"] = state
        });

    return Results.Redirect(authorizationUrl);
});

app.MapGet("/api/spotify/callback", async (
    string? code,
    string? state,
    string? error,
    SpotifyAuthorizationStateStore stateStore,
    ISpotifyTokenService tokenService,
    SpotifyTokenStore tokenStore,
    IOptions<SpotifyOptions> options) =>
{
    if (!string.IsNullOrWhiteSpace(error))
    {
        return Results.BadRequest(new
        {
            message = "Spotify authorization was not completed.",
            error
        });
    }

    if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(state))
    {
        return Results.BadRequest(new
        {
            message = "Spotify authorization response was missing required values."
        });
    }

    if (!stateStore.TryConsume(state))
    {
        return Results.BadRequest(new
        {
            message = "Spotify authorization state was invalid or expired."
        });
    }

    SpotifyToken token;

    try
    {
        token = await tokenService.ExchangeCodeAsync(code);
    }
    catch (HttpRequestException)
    {
        return Results.Problem(
            title: "Spotify token exchange failed",
            detail: "Spotify did not accept the authorization code.",
            statusCode: StatusCodes.Status502BadGateway);
    }

    await tokenStore.SaveAsync(token);

    var frontendUrl = options.Value.FrontendBaseUrl.TrimEnd('/');
    var playlistsUrl = QueryHelpers.AddQueryString(
        $"{frontendUrl}/playlists",
        "spotify",
        "connected");

    return Results.Redirect(playlistsUrl);
});

app.MapGet("/api/spotify/playlists", async (
    ISpotifyPlaylistClient playlistClient,
    CancellationToken cancellationToken) =>
{
    try
    {
        var page = await playlistClient.GetCurrentUserPlaylistsAsync(
            cancellationToken: cancellationToken);

        var playlists = page.Items.Select(playlist => new SpotifyPlaylistResponse(
            playlist.Id,
            playlist.Name,
            playlist.Items?.Total ?? playlist.Tracks?.Total ?? 0,
            playlist.Images.FirstOrDefault()?.Url));

        return Results.Ok(playlists);
    }
    catch (InvalidOperationException)
    {
        return Results.Conflict(new
        {
            message = "Spotify is not connected or its connection cannot be refreshed."
        });
    }
    catch (HttpRequestException)
    {
        return Results.Problem(
            title: "Spotify playlist lookup failed",
            detail: "Spotify could not return the current user's playlists.",
            statusCode: StatusCodes.Status502BadGateway);
    }
})
    .WithName("GetSpotifyPlaylists")
    .WithSummary("Get the connected user's Spotify playlists")
    .WithDescription("Returns Spotify playlists available for import.")
    .Produces<IEnumerable<SpotifyPlaylistResponse>>(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status409Conflict)
    .Produces(StatusCodes.Status502BadGateway);

app.MapPost("/api/spotify/import/playlists/{spotifyPlaylistId}", async (
    string spotifyPlaylistId,
    ISpotifyImportService importService,
    CancellationToken cancellationToken) =>
{
    try
    {
        var result = await importService.ImportPlaylistAsync(
            spotifyPlaylistId,
            cancellationToken);

        return Results.Ok(new SpotifyImportResponse(
            result.PlaylistId,
            result.PlaylistName,
            result.ImportedItemCount,
            result.SkippedItemCount));
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new
        {
            message = exception.Message
        });
    }
    catch (KeyNotFoundException)
    {
        return Results.NotFound(new
        {
            message = "The Spotify playlist could not be found."
        });
    }
    catch (InvalidOperationException)
    {
        return Results.Conflict(new
        {
            message = "Spotify is not connected or its connection cannot be refreshed."
        });
    }
    catch (HttpRequestException)
    {
        return Results.Problem(
            title: "Spotify import failed",
            detail: "Spotify could not complete the playlist import.",
            statusCode: StatusCodes.Status502BadGateway);
    }
})
    .WithName("ImportSpotifyPlaylist")
    .WithSummary("Import a Spotify playlist")
    .WithDescription("Imports one Spotify playlist into the local music library.")
    .Produces<SpotifyImportResponse>(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status400BadRequest)
    .Produces(StatusCodes.Status404NotFound)
    .Produces(StatusCodes.Status409Conflict)
    .Produces(StatusCodes.Status502BadGateway);

// Song endpoints
app.MapGet("/api/songs", async (MusicAppContext dbContext) =>
{
    return await dbContext.Songs
        .Select(song => new SongDto(song.Id, song.Title, song.Artists, song.Album, song.ArtworkUrl, song.Duration))
        .ToListAsync();
});

app.MapGet("/api/songs/{id}", async (int id, MusicAppContext dbContext) =>
{
    var song = await dbContext.Songs.FindAsync(id);
    return song is not null
        ? Results.Ok(new SongDto(song.Id, song.Title, song.Artists, song.Album, song.ArtworkUrl, song.Duration))
        : Results.NotFound();
});

app.MapPost("/api/songs", async (Song newSong, MusicAppContext dbContext) =>
{
    newSong.Id = 0;

    dbContext.Songs.Add(newSong);
    await dbContext.SaveChangesAsync();


    return Results.Created($"/api/songs/{newSong.Id}",
        new SongDto(newSong.Id, newSong.Title, newSong.Artists, newSong.Album, newSong.ArtworkUrl, newSong.Duration));
});

app.MapPut("/api/songs/{id}", async (int id, Song updatedSong, MusicAppContext dbContext) =>
{
    var song = await dbContext.Songs.FindAsync(id);

    if (song == null)
    {
        return Results.NotFound();
    }

    song.Title = updatedSong.Title;
    song.Artists = updatedSong.Artists;
    song.Album = updatedSong.Album;
    song.Duration = updatedSong.Duration;

    await dbContext.SaveChangesAsync();

    return Results.Ok(new SongDto(song.Id, song.Title, song.Artists, song.Album, song.ArtworkUrl, song.Duration));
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

    return Results.Ok(new SongDto(song.Id, song.Title, song.Artists, song.Album, song.ArtworkUrl, song.Duration));
});

// Playlist endpoints
app.MapGet("/api/playlists", async (MusicAppContext dbContext) =>
{
    return await dbContext.Playlists.Select(p => new PlaylistDto(p.Id, p.Name, p.ArtworkUrl)).ToListAsync();
});

app.MapGet("/api/playlists/{id}", async (int id, MusicAppContext dbContext) =>
{
    var playlist = await dbContext.Playlists.FindAsync(id);
    return playlist is not null ? Results.Ok(new PlaylistDto(playlist.Id, playlist.Name, playlist.ArtworkUrl)) : Results.NotFound();
});

app.MapPost("/api/playlists", async (Playlist newPlaylist, MusicAppContext dbContext) =>
{
    newPlaylist.Id = 0;

    dbContext.Playlists.Add(newPlaylist);
    await dbContext.SaveChangesAsync();

    return Results.Created($"/api/playlists/{newPlaylist.Id}", new PlaylistDto(newPlaylist.Id, newPlaylist.Name, newPlaylist.ArtworkUrl));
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

    return Results.Ok(new PlaylistDto(playlist.Id, playlist.Name, playlist.ArtworkUrl));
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

    return Results.Ok(new PlaylistDto(playlist.Id, playlist.Name));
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

    var songs = playlist.PlaylistSongs
        .OrderBy(ps => ps.Position)
        .Select(ps => new SongInPlaylistDto(
            ps.Song.Id,
            ps.Song.Title,
            ps.Song.Artists,
            ps.Song.Album,
            ps.Song.ArtworkUrl,
            ps.Song.Duration,
            ps.Position,
            ps.Tier
        )).ToList();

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

    var song = new SongInPlaylistDto(
        playlistSong.Song.Id,
        playlistSong.Song.Title,
        playlistSong.Song.Artists,
        playlistSong.Song.Album,
        playlistSong.Song.ArtworkUrl,
        playlistSong.Song.Duration,
        playlistSong.Position,
        playlistSong.Tier
    );

    return Results.Ok(song);
});

app.MapPut("/api/playlists/{playlistId}/songs/{songId}/tier", async (
    int playlistId,
    int songId,
    UpdateSongTierRequest request,
    MusicAppContext dbContext,
    CancellationToken cancellationToken) =>
{
    var playlistSong = await dbContext.PlaylistSongs
        .Include(ps => ps.Song)
        .FirstOrDefaultAsync(
            ps => ps.PlaylistId == playlistId && ps.SongId == songId,
            cancellationToken);

    if (playlistSong == null)
    {
        return Results.NotFound();
    }

    playlistSong.Tier = request.Tier;
    await dbContext.SaveChangesAsync(cancellationToken);

    return Results.Ok(new SongInPlaylistDto(
        playlistSong.Song.Id,
        playlistSong.Song.Title,
        playlistSong.Song.Artists,
        playlistSong.Song.Album,
        playlistSong.Song.ArtworkUrl,
        playlistSong.Song.Duration,
        playlistSong.Position,
        playlistSong.Tier));
})
    .WithName("UpdatePlaylistSongTier")
    .WithSummary("Assign a tier to a playlist song")
    .WithDescription("Assigns an S-through-F tier to a song within a specific playlist.")
    .Produces<SongInPlaylistDto>(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status404NotFound);

app.MapDelete("/api/playlists/{playlistId}/songs/{songId}/tier", async (
    int playlistId,
    int songId,
    MusicAppContext dbContext,
    CancellationToken cancellationToken) =>
{
    var playlistSong = await dbContext.PlaylistSongs
        .Include(ps => ps.Song)
        .FirstOrDefaultAsync(
            ps => ps.PlaylistId == playlistId && ps.SongId == songId,
            cancellationToken);

    if (playlistSong == null)
    {
        return Results.NotFound();
    }

    playlistSong.Tier = null;
    await dbContext.SaveChangesAsync(cancellationToken);

    return Results.Ok(new SongInPlaylistDto(
        playlistSong.Song.Id,
        playlistSong.Song.Title,
        playlistSong.Song.Artists,
        playlistSong.Song.Album,
        playlistSong.Song.ArtworkUrl,
        playlistSong.Song.Duration,
        playlistSong.Position,
        playlistSong.Tier));
})
    .WithName("ClearPlaylistSongTier")
    .WithSummary("Clear a playlist song tier")
    .WithDescription("Removes the tier assignment from a song within a specific playlist.")
    .Produces<SongInPlaylistDto>(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status404NotFound);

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
        Position = (await dbContext.PlaylistSongs.Where(ps => ps.PlaylistId == playlistId).MaxAsync(ps => (int?)ps.Position) ?? 0) + 1
            
    };

    dbContext.PlaylistSongs.Add(playlistSong);
    await dbContext.SaveChangesAsync();

    return Results.Created($"/api/playlists/{playlistId}/songs/{songId}", new SongInPlaylistDto(
        song.Id,
        song.Title,
        song.Artists,
        song.Album,
        song.ArtworkUrl,
        song.Duration,
        playlistSong.Position,
        playlistSong.Tier
    ));
});

app.MapPut("/api/playlists/{playlistId}/songs/{songId}", async (int playlistId, int songId, PlaylistSong updatedPlaylistSong, MusicAppContext dbContext) =>
{
    var playlistSong = await dbContext.PlaylistSongs
        .Include(ps => ps.Song)
        .FirstOrDefaultAsync(ps => ps.PlaylistId == playlistId && ps.SongId == songId);

    if (playlistSong == null)
    {
        return Results.NotFound();
    }

    playlistSong.Position = updatedPlaylistSong.Position;

    await dbContext.SaveChangesAsync();

    return Results.Ok(new SongInPlaylistDto(
        playlistSong.Song.Id,
        playlistSong.Song.Title,
        playlistSong.Song.Artists,
        playlistSong.Song.Album,
        playlistSong.Song.ArtworkUrl,
        playlistSong.Song.Duration,
        playlistSong.Position,
        playlistSong.Tier
    ));
});

app.MapDelete("/api/playlists/{playlistId}/songs/{songId}", async (int playlistId, int songId, MusicAppContext dbContext) =>
{
    var playlistSong = await dbContext.PlaylistSongs
        .Include(ps => ps.Song)
        .FirstOrDefaultAsync(ps => ps.PlaylistId == playlistId && ps.SongId == songId);

    if (playlistSong == null)
    {
        return Results.NotFound();
    }

    dbContext.PlaylistSongs.Remove(playlistSong);
    await dbContext.SaveChangesAsync();

    return Results.Ok(new SongInPlaylistDto(
        playlistSong.Song.Id,
        playlistSong.Song.Title,
        playlistSong.Song.Artists,
        playlistSong.Song.Album,
        playlistSong.Song.ArtworkUrl,
        playlistSong.Song.Duration,
        playlistSong.Position,
        playlistSong.Tier
    ));
});

app.Run();

public partial class Program;
