import type { Song } from './Song';

export interface PlaylistSong extends Song {
    position: number;
}