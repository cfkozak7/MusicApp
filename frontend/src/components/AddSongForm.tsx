import { useState } from 'react';
import './AddSongForm.css';
import type { Song } from '../types/Song';

interface AddSongFormProps {
    onAddSong: (song: Omit<Song, 'id'>) => void;
}

export default function AddSongForm({ onAddSong }: AddSongFormProps) {
    const [title, setTitle] = useState('');
    const [artist, setArtist] = useState('');
    const [album, setAlbum] = useState('');
    const [duration, setDuration] = useState(0);

    async function handleSubmit(event: React.SubmitEvent<HTMLFormElement>) {
        event.preventDefault();
        
        try {
            await onAddSong({
                title: title,
                artists: artist,
                album: album,
                duration: duration
            });

            setTitle('');
            setArtist('');
            setAlbum('');
            setDuration(0);
        } catch (error) {
            console.error('Error adding song:', error);
        }   
    }

    return (
        <div className="add-song-form">
            <div className="add-song-heading">
                <h2>Add New Song</h2>
            </div>
            <form className="song-form" onSubmit={handleSubmit}>
                <div className="form-field">
                    <label htmlFor="title">Title</label>
                    <input 
                        type="text" 
                        id="title" 
                        name="title" 
                        placeholder="Song Title" 
                        value={title}
                        onChange={(event) => setTitle(event.target.value)}
                    />
                </div>
                <div className="form-field">
                    <label htmlFor="artist">Artist</label>
                    <input 
                        type="text" 
                        id="artist" 
                        name="artist" 
                        placeholder="Artist" 
                        value={artist}
                        onChange={(event) => setArtist(event.target.value)}
                    />
                </div>
                <div className="form-field">
                    <label htmlFor="album">Album</label>
                    <input 
                        type="text" 
                        id="album" 
                        name="album" 
                        placeholder="Album" 
                        value={album}
                        onChange={(event) => setAlbum(event.target.value)}
                    />
                </div>
                <div className="form-field">
                    <label htmlFor="duration">Duration (seconds)</label>
                    <input 
                        type="number" 
                        id="duration" 
                        name="duration" 
                        placeholder="Duration (seconds)" 
                        value={duration}
                        onChange={(event) => setDuration(Number(event.target.value))}
                    />
                </div>
                <button className="button button-primary" type="submit">Add Song</button>
            </form>
        </div>
    );
}
