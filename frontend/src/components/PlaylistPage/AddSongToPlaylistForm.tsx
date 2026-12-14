import { useEffect, useState } from "react";
import type { Song } from "../../types/Song";

interface AddSongToPlaylistFormProps {
    onAddSong: (songId: number) => Promise<void>;
}

export default function AddSongToPlaylistForm({ onAddSong }: AddSongToPlaylistFormProps) {  
    const [selectedSongId, setSelectedSongId] = useState<number | null>(null);
    const [songs, setSongs] = useState<Song[]>([]);

    useEffect(() => {
        async function getSongs() {
            const response = await fetch('/api/songs');
            const songsFromApi: Song[] = await response.json();
            if (!response.ok) {
                throw new Error('Failed to fetch songs');
            }
            setSongs(songsFromApi);
        }

        getSongs();
    }, []);

    async function handleSubmit(e: React.FormEvent<HTMLFormElement>): Promise<void> {
        e.preventDefault();
        if (selectedSongId !== null) {
            await onAddSong(selectedSongId);
            setSelectedSongId(null);
        }
    };

    return (<form className="add-song-playlist-form" onSubmit={handleSubmit}>
                <select value={selectedSongId ?? ""} onChange={(e) => setSelectedSongId(e.target.value ? Number(e.target.value) : null)}>
                    <option value="">Select a song</option>
                    {songs.map((song) => (
                        <option key={song.id} value={song.id}>{song.title}</option>
                    ))}

                </select>
                <button className="button button-primary" type="submit">Add to Playlist</button>
            </form>)
}
