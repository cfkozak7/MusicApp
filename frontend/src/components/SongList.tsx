import SongRow from './SongRow'
import type { Song } from '../types/Song';
import './SongList.css'
import { useState } from 'react';

interface SongListProps {
    songs: Song[]
    onDeleteSong: (id: number) => void;
    onEditSong: (song: Song) => void;
}

export default function SongList({ songs, onDeleteSong, onEditSong }: SongListProps) {
    const [searchQuery, setSearchQuery] = useState<string>('');

    return (
        <>
            <div className="search-bar">
                <input type="text" placeholder="Search..." value={searchQuery} onChange={(e) => setSearchQuery(e.target.value)} />
            </div>
            <div className="song-list">
                {songs.filter((song) => song.title.includes(searchQuery)).map((song) => (
                    <SongRow key={song.id} song={song} onDelete={onDeleteSong} onEdit={onEditSong} />
                ))}
            </div>
        </>
    )
}