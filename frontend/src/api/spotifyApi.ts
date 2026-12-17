import type { SpotifyImportResult, SpotifyPlaylist } from "../types/SpotifyPlaylist";

export class SpotifyConnectionError extends Error {}

export function connectSpotify(): void {
    window.location.assign('/api/spotify/login');
}

export async function getSpotifyPlaylists(): Promise<SpotifyPlaylist[]> {
    const response = await fetch('/api/spotify/playlists');

    if (response.status === 401) throw new SpotifyConnectionError('Please reconnect Spotify.');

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
