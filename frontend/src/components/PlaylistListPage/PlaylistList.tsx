import { useState } from "react";
import type { Playlist } from "../../types/Playlist";
import PlaylistRow from "./PlaylistRow";
import './PlaylistList.css';

interface PlaylistListProps {
    playlists: Playlist[]
    onDeletePlaylist: (id: number) => void;
}

export default function PlaylistList({ playlists, onDeletePlaylist }: PlaylistListProps) {
    const [searchQuery, setSearchQuery] = useState<string>('');
    const filteredPlaylists = playlists.filter((playlist) =>
        playlist.name.toLowerCase().includes(searchQuery.toLowerCase())
    );

    return (
        <section className="playlist-list-section" aria-labelledby="playlist-list-heading">
            <div className="playlist-list-heading">
                <h2 id="playlist-list-heading">All Playlists</h2>
                <span>{playlists.length} {playlists.length === 1 ? 'playlist' : 'playlists'}</span>
            </div>
            <div className="search-bar">
                <input className="search-input" type="search" aria-label="Search playlists" placeholder="Search..." value={searchQuery} onChange={(e) => setSearchQuery(e.target.value)} />
            </div>
            <div className="playlist-list">
                {filteredPlaylists.map((playlist) => (
                    <PlaylistRow key={playlist.id} playlist={playlist} onDelete={onDeletePlaylist} />
                ))}
                {playlists.length === 0 && <p className="empty-playlists">No playlists yet.</p>}
                {playlists.length > 0 && filteredPlaylists.length === 0 && (
                    <p className="empty-playlists">No playlists match "{searchQuery}".</p>
                )}
            </div>
        </section>
    )
}
