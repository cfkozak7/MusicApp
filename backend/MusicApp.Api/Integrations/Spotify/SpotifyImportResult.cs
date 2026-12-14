namespace MusicApp.Api.Integrations.Spotify;

public sealed record SpotifyImportResult(
    int PlaylistId,
    string PlaylistName,
    int ImportedItemCount,
    int SkippedItemCount);
