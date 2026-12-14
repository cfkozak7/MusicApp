import type { Song, SongTier } from "../types/Song";

export async function updateSongTier(
    playlistId: string,
    songId: number,
    tier: SongTier,
): Promise<Song> {
    const response = await fetch(`/api/playlists/${playlistId}/songs/${songId}/tier`, {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify({ tier }),
    });

    if (!response.ok) {
        throw new Error('Failed to update song tier');
    }

    return response.json();
}

export async function clearSongTier(
    playlistId: string,
    songId: number,
): Promise<Song> {
    const response = await fetch(`/api/playlists/${playlistId}/songs/${songId}/tier`, {
        method: 'DELETE',
    });

    if (!response.ok) {
        throw new Error('Failed to clear song tier');
    }

    return response.json();
}
