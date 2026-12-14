import type { Playlist } from '../../types/Playlist';
import './PlaylistRow.css';
import { NavLink } from 'react-router';

interface PlaylistRowProps {
    playlist: Playlist;
    onDelete: (id: number) => void;
}

export default function PlaylistRow({ playlist, onDelete}: PlaylistRowProps) {
    return (
        <div className="playlist-row">
            <NavLink to={`/playlists/${playlist.id}`} className="playlist-name-link">
                <span className="playlist-name">{playlist.name}</span>
            </NavLink>
            <div className="playlist-actions">
                <button className="button button-danger" type="button" onClick={() => onDelete(playlist.id)}>Delete</button>
            </div>
        </div>
    );
}
