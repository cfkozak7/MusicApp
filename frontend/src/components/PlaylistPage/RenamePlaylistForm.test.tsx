import { cleanup, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, expect, it, vi } from 'vitest';
import { renamePlaylist } from '../../api/playlistApi';
import RenamePlaylistForm from './RenamePlaylistForm';

vi.mock('../../api/playlistApi', () => ({ renamePlaylist: vi.fn() }));
afterEach(() => { cleanup(); vi.resetAllMocks(); });

it('saves a trimmed name and notifies the parent', async () => {
    const user = userEvent.setup();
    const onRename = vi.fn();
    vi.mocked(renamePlaylist).mockResolvedValue({ id: 1, name: 'New name' });
    render(<RenamePlaylistForm playlist={{ id: 1, name: 'Old name' }} onRename={onRename} />);
    await user.click(screen.getByRole('button', { name: 'Rename' }));
    await user.clear(screen.getByLabelText('Playlist name'));
    await user.type(screen.getByLabelText('Playlist name'), ' New name ');
    await user.click(screen.getByRole('button', { name: 'Save' }));
    expect(renamePlaylist).toHaveBeenCalledWith(1, 'New name');
    expect(onRename).toHaveBeenCalledWith({ id: 1, name: 'New name' });
});

it('rejects a blank name and allows cancelling without saving', async () => {
    const user = userEvent.setup();
    render(<RenamePlaylistForm playlist={{ id: 1, name: 'Old name' }} onRename={vi.fn()} />);
    await user.click(screen.getByRole('button', { name: 'Rename' }));
    await user.clear(screen.getByLabelText('Playlist name'));
    await user.click(screen.getByRole('button', { name: 'Save' }));
    expect(screen.getByRole('alert')).toHaveTextContent('Enter a playlist name.');
    await user.click(screen.getByRole('button', { name: 'Cancel' }));
    expect(renamePlaylist).not.toHaveBeenCalled();
    expect(screen.getByRole('button', { name: 'Rename' })).toBeInTheDocument();
});

it('keeps the editor open when saving fails', async () => {
    const user = userEvent.setup();
    vi.mocked(renamePlaylist).mockRejectedValue(new Error('Network error'));
    render(<RenamePlaylistForm playlist={{ id: 1, name: 'Old name' }} onRename={vi.fn()} />);
    await user.click(screen.getByRole('button', { name: 'Rename' }));
    await user.click(screen.getByRole('button', { name: 'Save' }));
    expect(await screen.findByRole('alert')).toHaveTextContent('Failed to rename playlist');
    expect(screen.getByLabelText('Playlist name')).toHaveValue('Old name');
});
