import { useParams } from "react-router";
import type { Playlist } from "../../types/Playlist";
import { useEffect, useState } from "react";
import type { Song } from "../../types/Song";
import type { SongTier } from "../../types/Song";
import { clearSongTier, updateSongTier } from "../../api/playlistSongApi";
import AddSongToPlaylistForm from "./AddSongToPlaylistForm";
import PlaylistSongRow from "./PlaylistSongRow";
import PlaylistTierList from "./PlaylistTierList";
import './PlaylistPage.css';
import PageHeader from "../PageHeader";
import RenamePlaylistForm from "./RenamePlaylistForm";


export default function PlaylistPage() {
    const [playlist, setPlaylist] = useState<Playlist | null>(null);
    const [songs, setSongs] = useState<Song[]>([]);
    const [activeView, setActiveView] = useState<'songs' | 'tiers'>('songs');
    const { id: playlistID } = useParams();

    async function handleAddSong(songId: number) {
        if (!playlistID) {
            throw new Error('Playlist ID is missing');
        }

        const response = await fetch(`/api/playlists/${playlistID}/songs/${songId}`, {
            method: 'POST'
        });

        if (!response.ok) {
            throw new Error('Failed to add song to playlist');
        }
        // Fetch the updated list of songs in the playlist
        const songsResponse = await fetch(`/api/playlists/${playlistID}/songs`);
        const songsFromApi: Song[] = await songsResponse.json();
        setSongs(songsFromApi);
    }

    async function handleDeleteSong(songId: number) {
        if (!playlistID) {
            throw new Error('Playlist ID is missing');
        }

        const response = await fetch(`/api/playlists/${playlistID}/songs/${songId}`, {
            method: 'DELETE'
        });

        if (!response.ok) {
            throw new Error('Failed to remove song from playlist');
        }

        setSongs((currentSongs) => currentSongs.filter((song) => song.id !== songId));
    }

    async function handleTierChange(songId: number, tier: SongTier) {
        if (!playlistID) {
            throw new Error('Playlist ID is missing');
        }

        const updatedSong = await updateSongTier(playlistID, songId, tier);
        setSongs((currentSongs) => currentSongs.map((song) =>
            song.id === songId ? updatedSong : song));
    }

    async function handleTierClear(songId: number) {
        if (!playlistID) {
            throw new Error('Playlist ID is missing');
        }

        const updatedSong = await clearSongTier(playlistID, songId);
        setSongs((currentSongs) => currentSongs.map((song) =>
            song.id === songId ? updatedSong : song));
    }
    
    useEffect(() => {
        async function fetchPlaylist() {
            const response = await fetch(`/api/playlists/${playlistID}`);
            const playlistFromApi: Playlist = await response.json();

            if (!response.ok) {
                throw new Error('Failed to fetch playlist');
            }
            setPlaylist(playlistFromApi);

            const songsResponse = await fetch(`/api/playlists/${playlistID}/songs`);
            const songsFromApi: Song[] = await songsResponse.json();
            setSongs(songsFromApi);
        }

        fetchPlaylist();
    }, [playlistID]);

    return (
        <div className={`playlist-page ${activeView === 'tiers' ? 'playlist-page-tier-view' : ''}`}>
            {playlist ? <RenamePlaylistForm key={playlist.id} playlist={playlist} onRename={setPlaylist} />
                : <PageHeader title="Playlist" kicker="Playlist" />}

            <div className="playlist-view-tabs" role="tablist" aria-label="Playlist views">
                <button
                    className={`playlist-view-tab ${activeView === 'songs' ? 'playlist-view-tab-active' : ''}`}
                    type="button"
                    role="tab"
                    aria-selected={activeView === 'songs'}
                    onClick={() => setActiveView('songs')}
                >
                    Songs
                </button>
                <button
                    className={`playlist-view-tab ${activeView === 'tiers' ? 'playlist-view-tab-active' : ''}`}
                    type="button"
                    role="tab"
                    aria-selected={activeView === 'tiers'}
                    onClick={() => setActiveView('tiers')}
                >
                    Tier List
                </button>
            </div>

            {activeView === 'songs' && (
                <div role="tabpanel" aria-label="Songs">
                    <section className="playlist-add-section" aria-labelledby="add-song-heading">
                        <h2 id="add-song-heading">Add Song</h2>
                        <AddSongToPlaylistForm onAddSong={handleAddSong} playlistSongIds={songs.map((song) => song.id)}/>
                    </section>

                    <section className="playlist-tracks-section" aria-labelledby="playlist-tracks-heading">
                        <div className="playlist-tracks-heading">
                            <h2 id="playlist-tracks-heading">Songs</h2>
                            <span>{songs.length} {songs.length === 1 ? 'song' : 'songs'}</span>
                        </div>
                        <div className="playlist-song-list">
                            {songs.map((song) => (
                                <PlaylistSongRow
                                    key={song.id}
                                    song={song}
                                    onDelete={handleDeleteSong}
                                    onTierChange={handleTierChange}
                                    onTierClear={handleTierClear}
                                />
                            ))}
                            {songs.length === 0 && <p className="empty-playlist">No songs in this playlist.</p>}
                        </div>
                    </section>
                </div>
            )}

            {activeView === 'tiers' && songs.length > 0 && (
                <PlaylistTierList
                    songs={songs}
                    onDelete={handleDeleteSong}
                    onTierChange={handleTierChange}
                    onTierClear={handleTierClear}
                />
            )}

            {activeView === 'tiers' && songs.length === 0 && (
                <p className="empty-playlist" role="tabpanel">No songs in this playlist.</p>
            )}
        </div>
    )
}
