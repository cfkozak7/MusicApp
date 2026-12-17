import { useEffect, useState } from "react";
import type { Song } from "../../types/Song";

interface AddSongToPlaylistFormProps {
    onAddSong: (songId: number) => Promise<void>;
    playlistSongIds?: number[];
}

export default function AddSongToPlaylistForm({ onAddSong, playlistSongIds = [] }: AddSongToPlaylistFormProps) {
    const [selectedSongId, setSelectedSongId] = useState<number | null>(null);
    const [songs, setSongs] = useState<Song[]>([]);
    const existingIds = new Set(playlistSongIds);
    const availableSongs = songs.filter((song) => !existingIds.has(song.id));
    const validSelection = selectedSongId !== null && availableSongs.some((song) => song.id === selectedSongId);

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
        if (selectedSongId !== null && validSelection) {
            await onAddSong(selectedSongId);
            setSelectedSongId(null);
        }
    };

    return (<form className="add-song-playlist-form" onSubmit={handleSubmit}>
                <select value={validSelection ? selectedSongId! : ""} onChange={(e) => setSelectedSongId(e.target.value ? Number(e.target.value) : null)}>
                    <option value="">{availableSongs.length === 0 ? 'No songs available to add' : 'Select a song'}</option>
                    {availableSongs.map((song) => (
                        <option key={song.id} value={song.id}>{song.title}</option>
                    ))}

                </select>
                <button className="button button-primary" type="submit" disabled={!validSelection}>Add to Playlist</button>
            </form>)
}
