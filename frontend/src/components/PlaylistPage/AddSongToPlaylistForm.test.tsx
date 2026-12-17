import { cleanup, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import AddSongToPlaylistForm from './AddSongToPlaylistForm';

const songs = [
    {
        id: 1,
        title: 'First Song',
        artists: 'First Artist',
        album: 'First Album',
        duration: 180,
    },
    {
        id: 2,
        title: 'Second Song',
        artists: 'Second Artist',
        album: 'Second Album',
        duration: 210,
    },
];

describe('AddSongToPlaylistForm', () => {
    const fetchMock = vi.fn();

    beforeEach(() => {
        fetchMock.mockReset();
        fetchMock.mockResolvedValue({
            ok: true,
            json: async () => songs,
        });
        vi.stubGlobal('fetch', fetchMock);
    });

    afterEach(() => {
        cleanup();
        vi.restoreAllMocks();
    });

    it('loads available songs into the select', async () => {
        render(<AddSongToPlaylistForm onAddSong={vi.fn().mockResolvedValue(undefined)} />);

        expect(await screen.findByRole('option', { name: 'First Song' })).toBeInTheDocument();
        expect(screen.getByRole('option', { name: 'Second Song' })).toBeInTheDocument();
        expect(fetchMock).toHaveBeenCalledWith('/api/songs');
    });

    it('adds the selected song and resets the selection', async () => {
        const user = userEvent.setup();
        const onAddSong = vi.fn().mockResolvedValue(undefined);

        render(<AddSongToPlaylistForm onAddSong={onAddSong} />);

        const select = await screen.findByRole('combobox');
        await user.selectOptions(select, '2');
        await user.click(screen.getByRole('button', { name: 'Add to Playlist' }));

        await waitFor(() => expect(onAddSong).toHaveBeenCalledWith(2));
        expect(select).toHaveValue('');
    });

    it('updates available options as playlist membership changes', async () => {
        const onAddSong = vi.fn();
        const { rerender } = render(<AddSongToPlaylistForm onAddSong={onAddSong} playlistSongIds={[1]} />);
        expect(await screen.findByRole('option', { name: 'Second Song' })).toBeInTheDocument();
        expect(screen.queryByRole('option', { name: 'First Song' })).not.toBeInTheDocument();
        rerender(<AddSongToPlaylistForm onAddSong={onAddSong} playlistSongIds={[1, 2]} />);
        expect(screen.queryByRole('option', { name: 'Second Song' })).not.toBeInTheDocument();
        expect(screen.getByRole('option', { name: 'No songs available to add' })).toBeInTheDocument();
        expect(screen.getByRole('button', { name: 'Add to Playlist' })).toBeDisabled();
        rerender(<AddSongToPlaylistForm onAddSong={onAddSong} playlistSongIds={[2]} />);
        expect(screen.getByRole('option', { name: 'First Song' })).toBeInTheDocument();
    });

    it('does not submit when no song is selected', async () => {
        const user = userEvent.setup();
        const onAddSong = vi.fn().mockResolvedValue(undefined);

        render(<AddSongToPlaylistForm onAddSong={onAddSong} />);

        await user.click(screen.getByRole('button', { name: 'Add to Playlist' }));

        expect(onAddSong).not.toHaveBeenCalled();
    });
});
