import { useCallback, useEffect, useState } from "react";
import { useSearchParams } from "react-router";
import type { Playlist } from "../../types/Playlist";
import { createPlaylist, deletePlaylist, getPlaylists } from "../../api/playlistApi";
import PageHeader from "../PageHeader";
import { notifyPlaylistsChanged } from "../../api/playlistEvents";
import AddPlaylistForm from "./AddPlaylistForm";
import PlaylistList from "./PlaylistList";
import SpotifyImportPanel from "./SpotifyImportPanel";
import './PlaylistListPage.css';

export default function PlaylistListPage() {
    const [searchParams] = useSearchParams();
    const [playlists, setPlaylists] = useState<Playlist[]>([]);
    const [isLoading, setIsLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [actionError, setActionError] = useState<string | null>(null);
    const spotifyStatus = searchParams.get('spotify');

    const fetchPlaylists = useCallback(() => {
        return getPlaylists()
            .then(setPlaylists)
            .catch(fetchError => {
                setError(fetchError instanceof Error ? fetchError.message : 'Failed to fetch playlists');
            })
            .finally(() => {
                setIsLoading(false);
            });
    }, []);

    useEffect(() => {
        fetchPlaylists();
    }, [fetchPlaylists]);

    async function handleAddPlaylist(playlist: Omit<Playlist, 'id'>) {
        try {
            setActionError(null);
            const createdPlaylist = await createPlaylist(playlist);
            setPlaylists(currentPlaylists => [...currentPlaylists, createdPlaylist]);
            notifyPlaylistsChanged();
        } catch (addError) {
            setActionError('Failed to add playlist. Please try again.');
            throw addError;
        }
    }

    async function handleDeletePlaylist(id: number) {
        try {
            setActionError(null);
            await deletePlaylist(id);
            setPlaylists(currentPlaylists => currentPlaylists.filter(playlist => playlist.id !== id));
            notifyPlaylistsChanged();
        } catch {
            setActionError('Failed to delete playlist. Please try again.');
        }
    }

    return (
        <div className="playlist-directory">
            <PageHeader title="Playlists" />
            {spotifyStatus === 'connected' && (
                <p className="playlist-status" role="status">Spotify connected successfully.</p>
            )}
            {actionError && <p className="playlist-status playlist-status-error" role="alert">{actionError}</p>}
            {isLoading && <p className="playlist-status">Loading playlists...</p>}
            {error && <p className="playlist-status playlist-status-error" role="alert">{error}</p>}
            {!isLoading && !error && (
                <>
                    <SpotifyImportPanel onImportComplete={async () => {
                        setIsLoading(true);
                        setError(null);
                        notifyPlaylistsChanged();
                        await fetchPlaylists();
                    }} />
                    <AddPlaylistForm onAddPlaylist={handleAddPlaylist}/>
                    <PlaylistList playlists={playlists} onDeletePlaylist={handleDeletePlaylist}/>
                </>
            )}
        </div>
    );
}
