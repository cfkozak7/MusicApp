import type { Playlist } from "../types/Playlist";

export async function getPlaylists(): Promise<Playlist[]> {
    const response = await fetch('/api/playlists');

    if (!response.ok) {
        throw new Error('Failed to fetch playlists');
    }

    return response.json();
}

export async function createPlaylist(playlist: Omit<Playlist, 'id'>): Promise<Playlist> {
    const response = await fetch('/api/playlists', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify(playlist),
    });

    if (!response.ok) {
        throw new Error('Failed to add playlist');
    }

    return response.json();
}

export async function deletePlaylist(id: number): Promise<void> {
    const response = await fetch(`/api/playlists/${id}`, {
        method: 'DELETE'
    });

    if (!response.ok) {
        throw new Error('Failed to delete playlist');
    }
}

export async function renamePlaylist(id: number, name: string): Promise<Playlist> {
    const response = await fetch(`/api/playlists/${id}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ name }),
    });
    if (!response.ok) throw new Error('Failed to rename playlist. Please try again.');
    return response.json();
}
