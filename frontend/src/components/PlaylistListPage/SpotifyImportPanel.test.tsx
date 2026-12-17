import { cleanup, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { getSpotifyPlaylists, importSpotifyPlaylist, SpotifyConnectionError } from '../../api/spotifyApi';
import SpotifyImportPanel from './SpotifyImportPanel';

vi.mock('../../api/spotifyApi', async (importOriginal) => ({
    ...await importOriginal<typeof import('../../api/spotifyApi')>(),
    connectSpotify: vi.fn(),
    getSpotifyPlaylists: vi.fn(),
    importSpotifyPlaylist: vi.fn(),
}));

const playlists = [
    { spotifyId: 'spotify-1', name: 'Road Trip', trackCount: 12 },
    { spotifyId: 'spotify-2', name: 'Quiet Focus', trackCount: 8 },
];

describe('SpotifyImportPanel', () => {
    beforeEach(() => {
        vi.mocked(getSpotifyPlaylists).mockReset();
        vi.mocked(importSpotifyPlaylist).mockReset();
    });

    afterEach(() => {
        cleanup();
        vi.restoreAllMocks();
    });

    it('shows only Connect Spotify when disconnected', async () => {
        vi.mocked(getSpotifyPlaylists).mockRejectedValue(new SpotifyConnectionError());
        render(<SpotifyImportPanel onImportComplete={vi.fn()} />);
        expect(await screen.findByRole('button', { name: 'Connect Spotify' })).toBeEnabled();
        expect(screen.queryByRole('button', { name: 'Load Playlists' })).not.toBeInTheDocument();
    });

    it('loads Spotify playlists into the selection list', async () => {
        vi.mocked(getSpotifyPlaylists).mockResolvedValue(playlists);

        render(<SpotifyImportPanel onImportComplete={vi.fn().mockResolvedValue(undefined)} />);

        await screen.findByRole('combobox');

        expect(screen.queryByRole('button', { name: 'Connect Spotify' })).not.toBeInTheDocument();

        expect(await screen.findByRole('option', { name: 'Road Trip (12 tracks)' })).toBeInTheDocument();
        expect(screen.getByRole('option', { name: 'Quiet Focus (8 tracks)' })).toBeInTheDocument();
        expect(getSpotifyPlaylists).toHaveBeenCalledOnce();
    });

    it('imports the selected playlist and refreshes the parent list', async () => {
        const user = userEvent.setup();
        const onImportComplete = vi.fn().mockResolvedValue(undefined);
        vi.mocked(getSpotifyPlaylists).mockResolvedValue(playlists);
        vi.mocked(importSpotifyPlaylist).mockResolvedValue({
            playlistId: 4,
            playlistName: 'Road Trip',
            importedItemCount: 3,
            skippedItemCount: 1,
        });

        render(<SpotifyImportPanel onImportComplete={onImportComplete} />);

        await screen.findByRole('combobox');
        await user.selectOptions(screen.getByLabelText('Playlist to import'), 'spotify-1');
        await user.click(screen.getByRole('button', { name: 'Import Playlist' }));

        await waitFor(() => {
            expect(importSpotifyPlaylist).toHaveBeenCalledWith('spotify-1');
            expect(onImportComplete).toHaveBeenCalledOnce();
        });
        expect(screen.getByRole('status')).toHaveTextContent('Imported 3 songs into Road Trip.');
    });

    it('shows an error when loading Spotify playlists fails', async () => {
        vi.mocked(getSpotifyPlaylists).mockRejectedValue(new Error('Spotify unavailable'));

        render(<SpotifyImportPanel onImportComplete={vi.fn().mockResolvedValue(undefined)} />);


        expect(await screen.findByRole('alert')).toHaveTextContent('Spotify unavailable');
    });

    it('shows an error when importing the selected playlist fails', async () => {
        const user = userEvent.setup();
        vi.mocked(getSpotifyPlaylists).mockResolvedValue(playlists);
        vi.mocked(importSpotifyPlaylist).mockRejectedValue(new Error('Import failed'));

        render(<SpotifyImportPanel onImportComplete={vi.fn().mockResolvedValue(undefined)} />);

        await screen.findByRole('combobox');
        await user.selectOptions(screen.getByLabelText('Playlist to import'), 'spotify-2');
        await user.click(screen.getByRole('button', { name: 'Import Playlist' }));

        expect(await screen.findByRole('alert')).toHaveTextContent('Import failed');
    });
});
