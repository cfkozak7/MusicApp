import { useState } from "react";
import { connectSpotify, getSpotifyPlaylists, importSpotifyPlaylist } from "../../api/spotifyApi";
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

    async function handleLoadPlaylists() {
        try {
            setIsLoading(true);
            setError(null);
            setStatus(null);
            setPlaylists(await getSpotifyPlaylists());
        } catch (loadError) {
            setError(loadError instanceof Error ? loadError.message : 'Failed to load Spotify playlists.');
        } finally {
            setIsLoading(false);
        }
    }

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
                <p>Connect Spotify to import one of your playlists.</p>
            </div>
            <div className="spotify-import-actions">
                <button className="button button-secondary" type="button" onClick={connectSpotify}>
                    Connect Spotify
                </button>
                <button className="button button-secondary" type="button" onClick={handleLoadPlaylists} disabled={isLoading}>
                    {isLoading ? 'Loading...' : 'Load Playlists'}
                </button>
            </div>
            {playlists.length > 0 && (
                <div className="spotify-import-selection">
                    <label htmlFor="spotify-playlist">Playlist to import</label>
                    <select
                        id="spotify-playlist"
                        value={selectedPlaylistId}
                        onChange={(event) => setSelectedPlaylistId(event.target.value)}
                    >
                        <option value="">Choose a playlist</option>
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
