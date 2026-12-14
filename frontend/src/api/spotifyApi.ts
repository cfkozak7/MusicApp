import type { SpotifyImportResult, SpotifyPlaylist } from "../types/SpotifyPlaylist";

export function connectSpotify(): void {
    window.location.assign('/api/spotify/login');
}

export async function getSpotifyPlaylists(): Promise<SpotifyPlaylist[]> {
    const response = await fetch('/api/spotify/playlists');

    if (!response.ok) {
        throw new Error('Failed to fetch Spotify playlists');
    }

    return response.json();
}

export async function importSpotifyPlaylist(
    spotifyPlaylistId: string): Promise<SpotifyImportResult> {
    const response = await fetch(
        `/api/spotify/import/playlists/${encodeURIComponent(spotifyPlaylistId)}`,
        { method: 'POST' });

    if (!response.ok) {
        throw new Error('Failed to import Spotify playlist');
    }

    return response.json();
}
