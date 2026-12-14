import { cleanup, render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, describe, expect, it, vi } from 'vitest';
import AddPlaylistForm from './AddPlaylistForm';

describe('AddPlaylistForm', () => {
    afterEach(() => {
        cleanup();
        vi.restoreAllMocks();
    });

    it('shows a validation error when the playlist name is blank', async () => {
        const user = userEvent.setup();
        const onAddPlaylist = vi.fn().mockResolvedValue(undefined);

        render(<AddPlaylistForm onAddPlaylist={onAddPlaylist} />);

        await user.click(screen.getByRole('button', { name: 'Add Playlist' }));

        expect(screen.getByRole('alert')).toHaveTextContent('Playlist name is required.');
        expect(screen.getByLabelText('Name')).toHaveAttribute('aria-invalid', 'true');
        expect(onAddPlaylist).not.toHaveBeenCalled();
    });

    it('clears the validation error when the user starts typing', async () => {
        const user = userEvent.setup();

        render(<AddPlaylistForm onAddPlaylist={vi.fn().mockResolvedValue(undefined)} />);

        await user.click(screen.getByRole('button', { name: 'Add Playlist' }));
        await user.type(screen.getByLabelText('Name'), 'Road Trip');

        expect(screen.queryByRole('alert')).not.toBeInTheDocument();
        expect(screen.getByLabelText('Name')).toHaveAttribute('aria-invalid', 'false');
    });

    it('trims the name, submits it, and clears the input', async () => {
        const user = userEvent.setup();
        const onAddPlaylist = vi.fn().mockResolvedValue(undefined);

        render(<AddPlaylistForm onAddPlaylist={onAddPlaylist} />);

        const input = screen.getByLabelText('Name');
        await user.type(input, '  Road Trip  ');
        await user.click(screen.getByRole('button', { name: 'Add Playlist' }));

        await waitFor(() => {
            expect(onAddPlaylist).toHaveBeenCalledWith({ name: 'Road Trip' });
        });
        expect(input).toHaveValue('');
    });

    it('preserves the input when adding the playlist fails', async () => {
        const user = userEvent.setup();
        const error = new Error('Request failed');
        const onAddPlaylist = vi.fn().mockRejectedValue(error);
        const consoleError = vi.spyOn(console, 'error').mockImplementation(() => undefined);

        render(<AddPlaylistForm onAddPlaylist={onAddPlaylist} />);

        const input = screen.getByLabelText('Name');
        await user.type(input, 'Road Trip');
        await user.click(screen.getByRole('button', { name: 'Add Playlist' }));

        await waitFor(() => expect(consoleError).toHaveBeenCalledWith('Error adding playlist:', error));
        expect(input).toHaveValue('Road Trip');
    });
});
