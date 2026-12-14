export type SongTier = 'S' | 'A' | 'B' | 'C' | 'D' | 'F';

export interface Song {
    id: number;
    title: string;
    artists: string;
    album?: string;
    artworkUrl?: string;
    duration: number;
    tier?: SongTier | null;
}
