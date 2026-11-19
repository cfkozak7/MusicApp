import './SongRow.css';
import type { Song } from '../types/Song';
import { useState } from 'react';

interface SongRowProps {
    song: Song;
    onDelete: (id: number) => void;
    onEdit: (song: Song) => void;
}

export default function SongRow({ song, onDelete, onEdit }: SongRowProps) {
    const [isBeingEdited, setIsBeingEdited] = useState<boolean>(false);
    const [editedTitle, setEditedTitle] = useState<string>(song.title);
    const [editedArtist, setEditedArtist] = useState<string>(song.artist);
    const [editedAlbum, setEditedAlbum] = useState<string>(song.album || '');
    const [editedDuration, setEditedDuration] = useState<number>(song.duration);

    function formatDuration(duration: number): string {
        const minutes = Math.floor(duration / 60);
        const seconds = duration % 60;
        return `${minutes}:${seconds.toString().padStart(2, '0')}`;
    }
    
    function startEdit() {
        setIsBeingEdited(true);
        setEditedTitle(song.title);
        setEditedArtist(song.artist);
        setEditedAlbum(song.album || '');
        setEditedDuration(song.duration);
    }

    function cancelEdit() {
        setIsBeingEdited(false);
    }

    function onSavePressed() {
        setIsBeingEdited(false);
        onEdit({
            id: song.id,
            title: editedTitle,
            artist: editedArtist,
            album: editedAlbum,
            duration: editedDuration
        });
    }
    
    if (!isBeingEdited) {
        return (
            <div className="song-row">
                <div className="song-basics">
                    <div className="song-title">{song.title}</div>
                    <div className="song-artist">{song.artist}</div>
                </div>
                <span className="song-album">{song.album || 'Unknown Album'}</span>
                <span className="song-duration">{formatDuration(song.duration)}</span>
                <div className="song-actions">
                    <button type="button" onClick={() => startEdit()}>Edit</button>
                    <button type="button" onClick={() => onDelete(song.id)}>Delete</button>
                </div>
            </div>
    );
    } else{
        return (
            <div className="song-row">
                <div className="song-basics">
                    <input type="text" className="editField" value={editedTitle} onChange={(e) => setEditedTitle(e.target.value)} />
                    <input type="text" className="editField" value={editedArtist} onChange={(e) => setEditedArtist(e.target.value)} />
                </div>
                <input type="text" className="editField" value={editedAlbum} onChange={(e) => setEditedAlbum(e.target.value)} />
                <input type="text" className="editField" value={editedDuration} onChange={(e) => setEditedDuration(parseFloat(e.target.value))} />
                <div className="song-actions">
                    <button type="button" onClick={() => cancelEdit()}>Cancel</button>
                    <button type="button" onClick={() => onSavePressed()}>Save</button>
                </div>
            </div>
        );
    }
}