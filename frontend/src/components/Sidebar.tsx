import { useEffect, useState } from "react";
import { NavLink } from 'react-router';
import type { Playlist } from "../types/Playlist";
import { getPlaylists } from "../api/playlistApi";
import './Sidebar.css';

export default function Sidebar() {
    const [playlists, setPlaylists] = useState<Playlist[]>([]);

    useEffect(() => {
        async function fetchPlaylists() {
            try {
                setPlaylists(await getPlaylists());
            } catch {
                setPlaylists([]);
            }
        }

        fetchPlaylists();
    }, []);

    return (
        <div className="sidebar">
            <div className="sidebar-brand">
                <span className="sidebar-mark">M</span>
                <span>Personal Music Tier List</span>
            </div>

            <nav className="sidebar-nav" aria-label="Main navigation">
                <NavLink to="/library" className="sidebar-link">Library</NavLink>
                <NavLink to="/playlists" className="sidebar-link">Playlists</NavLink>
            </nav>

            <div className="sidebar-playlists">
                <h2>Your playlists</h2>
                {playlists.map((playlist) => (
                    <NavLink
                        key={playlist.id}
                        to={`/playlists/${playlist.id}`}
                        className="sidebar-playlist-link"
                    >
                        {playlist.name}
                    </NavLink>
                ))}
            </div>
        </div>
    );
}
