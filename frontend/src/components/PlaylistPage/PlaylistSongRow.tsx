import { useState, type DragEvent } from "react";
import type { Song, SongTier } from "../../types/Song";
import './PlaylistSongRow.css';

interface PlaylistSongRowProps {
    song: Song;
    onDelete: (id: number) => void;
    onTierChange: (id: number, tier: SongTier) => Promise<void>;
    onTierClear: (id: number) => Promise<void>;
    compact?: boolean;
    isDraggable?: boolean;
    onDragStart?: (id: number) => void;
    onDragEnd?: () => void;
}

const tiers: SongTier[] = ['S', 'A', 'B', 'C', 'D', 'F'];

export default function PlaylistSongRow({
    song,
    onDelete,
    onTierChange,
    onTierClear,
    compact = false,
    isDraggable = false,
    onDragStart,
    onDragEnd,
}: PlaylistSongRowProps) {
    const [isSavingTier, setIsSavingTier] = useState(false);
    const [tierError, setTierError] = useState<string | null>(null);
    const [isDragging, setIsDragging] = useState(false);
    const minutes = Math.floor(song.duration / 60);
    const seconds = (song.duration % 60).toString().padStart(2, '0');

    async function handleTierChange(value: string) {
        try {
            setIsSavingTier(true);
            setTierError(null);

            if (value === '') {
                await onTierClear(song.id);
            } else {
                await onTierChange(song.id, value as SongTier);
            }
        } catch {
            setTierError('Failed to save tier.');
        } finally {
            setIsSavingTier(false);
        }
    }

    function handleDragStart(event: DragEvent<HTMLDivElement>) {
        event.dataTransfer?.setData('text/plain', String(song.id));
        if (event.dataTransfer) {
            event.dataTransfer.effectAllowed = 'move';
        }
        setIsDragging(true);
        onDragStart?.(song.id);
    }

    function handleDragEnd() {
        setIsDragging(false);
        onDragEnd?.();
    }

    return (
        <div
            className={`playlist-song-row ${compact ? 'playlist-song-row-compact' : ''} ${isDraggable ? 'playlist-song-row-draggable' : ''} ${isDragging ? 'playlist-song-row-dragging' : ''}`}
            draggable={isDraggable}
            onDragStart={isDraggable ? handleDragStart : undefined}
            onDragEnd={isDraggable ? handleDragEnd : undefined}
        >
            <div className="playlist-song-details">
                <div className="playlist-song-title" title={song.title}>{song.title}</div>
                <div className="playlist-song-artist" title={song.artists}>{song.artists}</div>
            </div>
            {!compact && <div className="playlist-song-album">{song.album || 'Unknown Album'}</div>}
            {!compact && <div className="playlist-song-duration">{minutes}:{seconds}</div>}
            {!compact && <div className="playlist-song-tier">
                <label htmlFor={`song-tier-${song.id}`}>Tier</label>
                <select
                    id={`song-tier-${song.id}`}
                    aria-label={`Tier for ${song.title}`}
                    value={song.tier ?? ''}
                    onChange={(event) => handleTierChange(event.target.value)}
                    disabled={isSavingTier}
                >
                    <option value="">Unrated</option>
                    {tiers.map((tier) => <option key={tier} value={tier}>{tier}</option>)}
                </select>
                {tierError && <span className="playlist-song-tier-error" role="alert">{tierError}</span>}
            </div>}
            {!compact && <div className="playlist-song-actions">
                <button className="button button-danger" type="button" onClick={() => onDelete(song.id)}>Remove</button>
            </div>}
        </div>
    );
}
