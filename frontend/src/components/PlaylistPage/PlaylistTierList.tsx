import { useState, type DragEvent } from "react";
import type { Song, SongTier } from "../../types/Song";
import PlaylistSongRow from "./PlaylistSongRow";

interface PlaylistTierListProps {
    songs: Song[];
    onDelete: (id: number) => void;
    onTierChange: (id: number, tier: SongTier) => Promise<void>;
    onTierClear: (id: number) => Promise<void>;
}

const tierOrder: Array<SongTier | 'Unrated'> = ['S', 'A', 'B', 'C', 'D', 'F', 'Unrated'];

export default function PlaylistTierList({
    songs,
    onDelete,
    onTierChange,
    onTierClear,
}: PlaylistTierListProps) {
    const [draggedSongId, setDraggedSongId] = useState<number | null>(null);
    const [draggedOverTier, setDraggedOverTier] = useState<SongTier | 'Unrated' | null>(null);
    const [dragError, setDragError] = useState<string | null>(null);

    function handleDragStart(songId: number) {
        setDraggedSongId(songId);
        setDragError(null);
    }

    function handleDragEnd() {
        setDraggedSongId(null);
        setDraggedOverTier(null);
    }

    function handleDragOver(event: DragEvent<HTMLElement>, tier: SongTier | 'Unrated') {
        event.preventDefault();
        if (event.dataTransfer) {
            event.dataTransfer.dropEffect = 'move';
        }
        setDraggedOverTier(tier);
    }

    async function handleDrop(event: DragEvent<HTMLElement>, targetTier: SongTier | 'Unrated') {
        event.preventDefault();

        const songId = draggedSongId ?? Number(event.dataTransfer?.getData('text/plain'));
        const song = songs.find((candidate) => candidate.id === songId);

        setDraggedOverTier(null);

        if (!song || (targetTier !== 'Unrated' && song.tier === targetTier) ||
            (targetTier === 'Unrated' && !song.tier)) {
            return;
        }

        try {
            if (targetTier === 'Unrated') {
                await onTierClear(song.id);
            } else {
                await onTierChange(song.id, targetTier);
            }
        } catch {
            setDragError('Failed to move song to that tier.');
        } finally {
            setDraggedSongId(null);
        }
    }

    return (
        <section className="playlist-tier-section" aria-labelledby="playlist-tier-heading">
            <div className="playlist-tier-heading">
                <h2 id="playlist-tier-heading">Tier List</h2>
                <span>Ranked by you</span>
            </div>
            {dragError && <p className="playlist-tier-error" role="alert">{dragError}</p>}
            <div className="playlist-tier-list">
                {tierOrder.map((tier) => {
                    const tierSongs = songs.filter((song) =>
                        tier === 'Unrated' ? !song.tier : song.tier === tier);

                    return (
                        <section
                            className={`playlist-tier playlist-tier-${tier.toLowerCase()} ${draggedOverTier === tier ? 'playlist-tier-drag-over' : ''}`}
                            key={tier}
                            aria-labelledby={`playlist-tier-${tier.toLowerCase()}-heading`}
                            onDragOver={(event) => handleDragOver(event, tier)}
                            onDrop={(event) => handleDrop(event, tier)}
                        >
                            <div className="playlist-tier-label">
                                <span className="playlist-tier-letter" aria-hidden="true">{tier === 'Unrated' ? '?' : tier}</span>
                                <div>
                                    <h3 id={`playlist-tier-${tier.toLowerCase()}-heading`}>{tier}</h3>
                                    <span>{tierSongs.length} {tierSongs.length === 1 ? 'song' : 'songs'}</span>
                                </div>
                            </div>
                            <div className="playlist-tier-songs">
                                {tierSongs.map((song) => (
                                    <PlaylistSongRow
                                        key={song.id}
                                        song={song}
                                        onDelete={onDelete}
                                        onTierChange={onTierChange}
                                        onTierClear={onTierClear}
                                        compact
                                        isDraggable
                                        onDragStart={handleDragStart}
                                        onDragEnd={handleDragEnd}
                                    />
                                ))}
                                {tierSongs.length === 0 && <p className="playlist-tier-empty">No songs here yet.</p>}
                            </div>
                        </section>
                    );
                })}
            </div>
        </section>
    );
}
