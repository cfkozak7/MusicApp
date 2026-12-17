import { cleanup, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { MemoryRouter } from 'react-router';
import { createPlaylist, deletePlaylist, getPlaylists } from '../../api/playlistApi';
import PlaylistListPage from './PlaylistListPage';

vi.mock('../../api/spotifyApi', async (importOriginal) => ({
    ...await importOriginal<typeof import('../../api/spotifyApi')>(),
    getSpotifyPlaylists: vi.fn().mockResolvedValue([]),
}));

vi.mock('../../api/playlistApi', () => ({
    createPlaylist: vi.fn(),
    deletePlaylist: vi.fn(),
    getPlaylists: vi.fn(),
}));

const playlists = [
    { id: 1, name: 'Road Trip' },
    { id: 2, name: 'Quiet Focus' },
];

function renderPlaylistListPage() {
    return render(
        <MemoryRouter>
            <PlaylistListPage />
        </MemoryRouter>,
    );
}

describe('PlaylistListPage', () => {
    beforeEach(() => {
        vi.mocked(getPlaylists).mockReset();
        vi.mocked(createPlaylist).mockReset();
        vi.mocked(deletePlaylist).mockReset();
    });

    afterEach(() => {
        cleanup();
        vi.restoreAllMocks();
    });

    it('shows a loading message while playlists are being fetched', async () => {
        let resolveRequest: (value: typeof playlists) => void = () => undefined;
        vi.mocked(getPlaylists).mockReturnValue(new Promise((resolve) => {
            resolveRequest = resolve;
        }));

        renderPlaylistListPage();

        expect(screen.getByText('Loading playlists...')).toBeInTheDocument();

        resolveRequest(playlists);
        expect(await screen.findByRole('link', { name: 'Road Trip' })).toBeInTheDocument();
    });

    it('renders playlists after loading succeeds', async () => {
        vi.mocked(getPlaylists).mockResolvedValue(playlists);

        renderPlaylistListPage();

        expect(await screen.findByRole('link', { name: 'Road Trip' })).toBeInTheDocument();
        expect(screen.getByRole('link', { name: 'Quiet Focus' })).toBeInTheDocument();
        expect(screen.getByRole('heading', { name: 'Add Playlist' })).toBeInTheDocument();
    });

    it('shows an error when loading playlists fails', async () => {
        vi.mocked(getPlaylists).mockRejectedValue(new Error('Network unavailable'));

        renderPlaylistListPage();

        expect(await screen.findByRole('alert')).toHaveTextContent('Network unavailable');
        expect(screen.queryByText('Loading playlists...')).not.toBeInTheDocument();
        expect(screen.queryByRole('heading', { name: 'Add Playlist' })).not.toBeInTheDocument();
    });

    it('adds the created playlist to the list', async () => {
        const user = userEvent.setup();
        const createdPlaylist = { id: 3, name: 'Workout Mix' };
        vi.mocked(getPlaylists).mockResolvedValue(playlists);
        vi.mocked(createPlaylist).mockResolvedValue(createdPlaylist);

        renderPlaylistListPage();

        const input = await screen.findByLabelText('Name');
        await user.type(input, 'Workout Mix');
        await user.click(screen.getByRole('button', { name: 'Add Playlist' }));

        await waitFor(() => {
            expect(createPlaylist).toHaveBeenCalledWith({ name: 'Workout Mix' });
        });
        expect(screen.getByRole('link', { name: 'Workout Mix' })).toBeInTheDocument();
    });

    it('removes a playlist after deletion succeeds', async () => {
        const user = userEvent.setup();
        vi.mocked(getPlaylists).mockResolvedValue(playlists);
        vi.mocked(deletePlaylist).mockResolvedValue(undefined);

        renderPlaylistListPage();

        await screen.findByRole('link', { name: 'Road Trip' });
        await user.click(screen.getAllByRole('button', { name: 'Delete' })[0]);

        await waitFor(() => expect(deletePlaylist).toHaveBeenCalledWith(1));
        expect(screen.queryByRole('link', { name: 'Road Trip' })).not.toBeInTheDocument();
    });

    it('shows an error when deletion fails', async () => {
        const user = userEvent.setup();
        vi.mocked(getPlaylists).mockResolvedValue(playlists);
        vi.mocked(deletePlaylist).mockRejectedValue(new Error('Delete failed'));

        renderPlaylistListPage();

        await screen.findByRole('link', { name: 'Road Trip' });
        await user.click(screen.getAllByRole('button', { name: 'Delete' })[0]);

        expect(await screen.findByRole('alert')).toHaveTextContent('Failed to delete playlist. Please try again.');
        expect(screen.getByRole('link', { name: 'Road Trip' })).toBeInTheDocument();
    });
});
