namespace MusicApp.Api.DTOs;

/// <summary>
/// Represents a Spotify playlist that can be imported.
/// </summary>
public sealed record SpotifyPlaylistResponse(
    string SpotifyId,
    string Name,
    int TrackCount,
    string? ArtworkUrl);
