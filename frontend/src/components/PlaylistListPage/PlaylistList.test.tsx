import { cleanup, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, describe, expect, it, vi } from 'vitest';
import { MemoryRouter } from 'react-router';
import PlaylistList from './PlaylistList';

const playlists = [
    { id: 1, name: 'Road Trip' },
    { id: 2, name: 'Quiet Focus' },
];

function renderPlaylistList(
    playlistItems = playlists,
    onDeletePlaylist = vi.fn(),
) {
    return render(
        <MemoryRouter>
            <PlaylistList playlists={playlistItems} onDeletePlaylist={onDeletePlaylist} />
        </MemoryRouter>,
    );
}

describe('PlaylistList', () => {
    afterEach(() => {
        cleanup();
        vi.restoreAllMocks();
    });

    it('renders playlist names, links, and the total count', () => {
        renderPlaylistList();

        expect(screen.getByText('2 playlists')).toBeInTheDocument();
        expect(screen.getByRole('link', { name: 'Road Trip' })).toHaveAttribute('href', '/playlists/1');
        expect(screen.getByRole('link', { name: 'Quiet Focus' })).toHaveAttribute('href', '/playlists/2');
    });

    it('filters playlists case-insensitively', async () => {
        const user = userEvent.setup();

        renderPlaylistList();
        await user.type(screen.getByRole('searchbox', { name: 'Search playlists' }), 'ROAD');

        expect(screen.getByRole('link', { name: 'Road Trip' })).toBeInTheDocument();
        expect(screen.queryByRole('link', { name: 'Quiet Focus' })).not.toBeInTheDocument();
    });

    it('shows a message when no playlists exist', () => {
        renderPlaylistList([]);

        expect(screen.getByText('No playlists yet.')).toBeInTheDocument();
    });

    it('shows a search-specific message when no playlists match', async () => {
        const user = userEvent.setup();

        renderPlaylistList();
        await user.type(screen.getByRole('searchbox', { name: 'Search playlists' }), 'Workout');

        expect(screen.getByText('No playlists match "Workout".')).toBeInTheDocument();
    });

    it('passes the deleted playlist id to the delete callback', async () => {
        const user = userEvent.setup();
        const onDeletePlaylist = vi.fn();

        renderPlaylistList(playlists, onDeletePlaylist);
        await user.click(screen.getAllByRole('button', { name: 'Delete' })[0]);

        expect(onDeletePlaylist).toHaveBeenCalledWith(1);
    });
});
