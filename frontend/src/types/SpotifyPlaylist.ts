export interface SpotifyPlaylist {
    spotifyId: string;
    name: string;
    trackCount: number;
    artworkUrl?: string;
}

export interface SpotifyImportResult {
    playlistId: number;
    playlistName: string;
    importedItemCount: number;
    skippedItemCount: number;
}
