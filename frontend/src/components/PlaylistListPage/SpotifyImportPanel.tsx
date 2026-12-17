import { useEffect, useState } from "react";
import { connectSpotify, getSpotifyPlaylists, importSpotifyPlaylist, SpotifyConnectionError } from "../../api/spotifyApi";
import type { SpotifyPlaylist } from "../../types/SpotifyPlaylist";
import './SpotifyImportPanel.css';

interface SpotifyImportPanelProps {
    onImportComplete: () => Promise<void>;
}

export default function SpotifyImportPanel({ onImportComplete }: SpotifyImportPanelProps) {
    const [playlists, setPlaylists] = useState<SpotifyPlaylist[]>([]);
    const [selectedPlaylistId, setSelectedPlaylistId] = useState('');
    const [isLoading, setIsLoading] = useState(false);
    const [status, setStatus] = useState<string | null>(null);
    const [error, setError] = useState<string | null>(null);
    const [connected, setConnected] = useState(false);
    const [isCheckingConnection, setIsCheckingConnection] = useState(true);

    useEffect(() => {
        let active = true;
        async function checkConnection() {
            try {
                const result = await getSpotifyPlaylists();
                if (active) {
                    setPlaylists(result);
                    setConnected(true);
                }
            } catch (loadError) {
                if (active && !(loadError instanceof SpotifyConnectionError)) {
                    setError(loadError instanceof Error ? loadError.message : 'Failed to load Spotify playlists.');
                }
            } finally {
                if (active) setIsCheckingConnection(false);
            }
        }
        checkConnection();
        return () => { active = false; };
    }, []);

    async function handleImport() {
        if (!selectedPlaylistId) {
            return;
        }

        try {
            setIsLoading(true);
            setError(null);
            const result = await importSpotifyPlaylist(selectedPlaylistId);
            await onImportComplete();
            setStatus(
                `Imported ${result.importedItemCount} song${result.importedItemCount === 1 ? '' : 's'} into ${result.playlistName}.`);
        } catch (importError) {
            setError(importError instanceof Error ? importError.message : 'Failed to import Spotify playlist.');
        } finally {
            setIsLoading(false);
        }
    }

    return (
        <section className="spotify-import-panel" aria-labelledby="spotify-import-heading">
            <div>
                <h2 id="spotify-import-heading">Spotify</h2>
                <p>{connected ? 'Spotify is connected. Choose a playlist to import.' : 'Connect Spotify to import one of your playlists.'}</p>
            </div>
            {isCheckingConnection && <p role="status">Loading Spotify playlists...</p>}
            {!connected && !isCheckingConnection && <div className="spotify-import-actions">
                <button className="button button-secondary" type="button" onClick={connectSpotify}>Connect Spotify</button>
            </div>}
            {connected && (
                <div className="spotify-import-selection">
                    <select
                        id="spotify-playlist"
                        aria-label="Playlist to import"
                        disabled={isLoading || playlists.length === 0}
                        value={selectedPlaylistId}
                        onChange={(event) => setSelectedPlaylistId(event.target.value)}
                    >
                        <option value="">{playlists.length === 0 ? 'No Spotify playlists found' : 'Choose a playlist'}</option>
                        {playlists.map((playlist) => (
                            <option key={playlist.spotifyId} value={playlist.spotifyId}>
                                {playlist.name} ({playlist.trackCount} tracks)
                            </option>
                        ))}
                    </select>
                    <button className="button button-primary" type="button" onClick={handleImport} disabled={!selectedPlaylistId || isLoading}>
                        Import Playlist
                    </button>
                </div>
            )}
            {status && <p className="spotify-import-status" role="status">{status}</p>}
            {error && <p className="spotify-import-error" role="alert">{error}</p>}
        </section>
    );
}
