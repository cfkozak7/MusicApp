import { useEffect, useState } from "react";
import { NavLink } from 'react-router';
import type { Playlist } from "../types/Playlist";
import { getPlaylists } from "../api/playlistApi";
import { playlistsChangedEvent } from "../api/playlistEvents";
import './Sidebar.css';

export default function Sidebar() {
    const [playlists, setPlaylists] = useState<Playlist[]>([]);

    useEffect(() => {
        let requestVersion = 0;
        let active = true;
        async function fetchPlaylists() {
            const version = ++requestVersion;
            try {
                const updatedPlaylists = await getPlaylists();
                if (active && version === requestVersion) setPlaylists(updatedPlaylists);
            } catch {
                // Keep the last successful list if a refresh fails.
            }
        }

        fetchPlaylists();
        window.addEventListener(playlistsChangedEvent, fetchPlaylists);
        return () => {
            active = false;
            window.removeEventListener(playlistsChangedEvent, fetchPlaylists);
        };
    }, []);

    return (
        <div className="sidebar">
            <div className="sidebar-brand">
                <span>Music Tiers</span>
            </div>

            <nav className="sidebar-nav" aria-label="Main navigation">
                <NavLink to="/library" className="sidebar-link">Songs</NavLink>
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
