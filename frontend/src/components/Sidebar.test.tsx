import { cleanup, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router';
import { afterEach, expect, it, vi } from 'vitest';
import Sidebar from './Sidebar';
import PlaylistListPage from './PlaylistListPage/PlaylistListPage';
import { deletePlaylist, getPlaylists } from '../api/playlistApi';

vi.mock('../api/playlistApi', () => ({
    getPlaylists: vi.fn(),
    createPlaylist: vi.fn(),
    deletePlaylist: vi.fn(),
}));

afterEach(() => {
    cleanup();
    vi.resetAllMocks();
});

it('removes a deleted playlist from both the page and sidebar without a reload', async () => {
    const user = userEvent.setup();
    vi.mocked(getPlaylists).mockResolvedValue([{ id: 1, name: 'Road Trip' }]);
    vi.mocked(deletePlaylist).mockImplementation(async () => {
        vi.mocked(getPlaylists).mockResolvedValue([]);
    });

    render(<MemoryRouter><Sidebar /><PlaylistListPage /></MemoryRouter>);

    await waitFor(() => expect(screen.getAllByRole('link', { name: 'Road Trip' })).toHaveLength(2));
    await user.click(screen.getByRole('button', { name: 'Delete' }));

    await waitFor(() => expect(screen.queryByRole('link', { name: 'Road Trip' })).not.toBeInTheDocument());
    expect(deletePlaylist).toHaveBeenCalledWith(1);
});
