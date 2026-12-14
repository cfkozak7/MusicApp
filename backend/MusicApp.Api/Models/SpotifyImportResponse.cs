namespace MusicApp.Api.DTOs;

/// <summary>
/// Summarizes the result of importing a Spotify playlist.
/// </summary>
public sealed record SpotifyImportResponse(
    int PlaylistId,
    string PlaylistName,
    int ImportedItemCount,
    int SkippedItemCount);
