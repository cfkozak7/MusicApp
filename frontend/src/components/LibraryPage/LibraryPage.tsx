import { useEffect, useState } from 'react'

import './LibraryPage.css'
import SongList from './SongList'
import type { Song } from '../../types/Song'
import AddSongForm from '../AddSongForm'
import PageHeader from '../PageHeader'

export default function LibraryPage() {
  const [songs, setSongs] = useState<Song[]>([]);

  useEffect(() => {
    async function fetchSongs() {
      const response = await fetch('/api/songs');
      const songsFromApi: Song[] = await response.json();

      if (!response.ok) {
      throw new Error('Failed to fetch songs');
      }
      setSongs(songsFromApi);
    }
    
    fetchSongs();
  }, []);
  
  
  async function handleDeleteSong(id: number) {
    const response = await fetch(`/api/songs/${id}`, {
      method: 'DELETE'
    });

    if (!response.ok) {
      throw new Error('Failed to delete song');
    }

    setSongs(currentSongs => currentSongs.filter(song => song.id !== id));
  }

  async function handleEditSong(editedSong: Song) {
    const response = await fetch(`/api/songs/${editedSong.id}`, {
      method: 'PUT',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(editedSong),
    });

    if (!response.ok) {
      throw new Error('Failed to edit song');
    }

    setSongs(currentSongs => currentSongs.map(song => song.id === editedSong.id ? editedSong : song));
  }

  async function handleAddSong(song: Omit<Song, 'id'>) {
    const response = await fetch('/api/songs', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(song),
    });

    if (!response.ok) {
      throw new Error('Failed to add song');
    }

    const createdSong: Song = await response.json();

    setSongs(currentSongs => [...currentSongs, createdSong]);
  }

  return (
    <div className="library-page">
      <PageHeader title="Library" />
      <AddSongForm onAddSong={handleAddSong} />
      <SongList songs={songs} onDeleteSong={handleDeleteSong} onEditSong={handleEditSong} />
    </div>
  );
}
