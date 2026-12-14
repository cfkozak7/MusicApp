import SongRow from './SongRow'
import type { Song } from '../../types/Song';
import './SongList.css'
import { useState } from 'react';

interface SongListProps {
    songs: Song[]
    onDeleteSong: (id: number) => void;
    onEditSong: (song: Song) => void;
}

export default function SongList({ songs, onDeleteSong, onEditSong }: SongListProps) {
    const [searchQuery, setSearchQuery] = useState<string>('');
    const filteredSongs = songs.filter((song) =>
        song.title.toLowerCase().includes(searchQuery.toLowerCase())
    );

    return (
        <section className="library-list-section" aria-labelledby="library-list-heading">
            <div className="library-list-heading">
                <div>
                    <h2 id="library-list-heading">All songs</h2>
                </div>
                <span className="song-count">{songs.length} {songs.length === 1 ? 'song' : 'songs'}</span>
            </div>

            <div className="search-bar">
                <input className="search-input" type="search" aria-label="Search songs" placeholder="Search by title..." value={searchQuery} onChange={(e) => setSearchQuery(e.target.value)} />
            </div>

            <div className="song-list">
                {filteredSongs.map((song) => (
                    <SongRow key={song.id} song={song} onDelete={onDeleteSong} onEdit={onEditSong} />
                ))}
                {songs.length === 0 && <p className="empty-library">Your library is empty. Add your first song above.</p>}
                {songs.length > 0 && filteredSongs.length === 0 && (
                    <p className="empty-library">No songs match “{searchQuery}”.</p>
                )}
            </div>
        </section>
    )
}
