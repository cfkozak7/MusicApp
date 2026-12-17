import { useState, type FormEvent } from 'react';
import type { Playlist } from '../../types/Playlist';
import { renamePlaylist } from '../../api/playlistApi';
import { notifyPlaylistsChanged } from '../../api/playlistEvents';
import PageHeader from '../PageHeader';

interface Props {
    playlist: Playlist;
    onRename: (playlist: Playlist) => void;
}

export default function RenamePlaylistForm({ playlist, onRename }: Props) {
    const [editing, setEditing] = useState(false);
    const [name, setName] = useState(playlist.name);
    const [saving, setSaving] = useState(false);
    const [error, setError] = useState<string | null>(null);

    async function handleSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        const trimmedName = name.trim();
        if (!trimmedName) {
            setError('Enter a playlist name.');
            return;
        }
        setSaving(true);
        setError(null);
        try {
            const updated = await renamePlaylist(playlist.id, trimmedName);
            onRename(updated);
            notifyPlaylistsChanged();
            setEditing(false);
        } catch {
            setError('Failed to rename playlist. Please try again.');
        } finally {
            setSaving(false);
        }
    }

    if (!editing) return <div className="playlist-header">
        <PageHeader title={playlist.name} kicker="Playlist" />
        <button className="button button-secondary" type="button" onClick={() => {
        setName(playlist.name);
        setError(null);
        setEditing(true);
    }}>Rename</button></div>;

    return <form className="playlist-rename-form" onSubmit={handleSubmit}>
        <div className="playlist-rename-title">
            <p className="page-header-kicker">Playlist</p>
            <input id="playlist-name" aria-label="Playlist name" className="playlist-title-input" value={name}
                onChange={(event) => setName(event.target.value)} disabled={saving} autoFocus
                onFocus={(event) => event.currentTarget.select()}
                onKeyDown={(event) => { if (event.key === 'Escape' && !saving) setEditing(false); }} />
        </div>
        <div className="playlist-rename-actions">
            <button className="button button-primary" type="submit" disabled={saving}>{saving ? 'Saving...' : 'Save'}</button>
            <button className="button button-secondary" type="button" disabled={saving} onClick={() => setEditing(false)}>Cancel</button>
        </div>
        {error && <p role="alert">{error}</p>}
    </form>;
}
