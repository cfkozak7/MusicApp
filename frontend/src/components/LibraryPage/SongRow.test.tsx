import { cleanup, fireEvent, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, describe, expect, it, vi } from 'vitest';
import SongRow from './SongRow';

const song = {
    id: 1,
    title: 'Road Song',
    artists: 'The Travelers',
    album: 'Open Roads',
    duration: 245,
};

describe('SongRow', () => {
    afterEach(() => {
        cleanup();
        vi.restoreAllMocks();
    });

    it('renders song details and formats the duration', () => {
        render(<SongRow song={song} onDelete={vi.fn()} onEdit={vi.fn()} />);

        expect(screen.getByText('Road Song')).toBeInTheDocument();
        expect(screen.getByText('The Travelers')).toBeInTheDocument();
        expect(screen.getByText('Open Roads')).toBeInTheDocument();
        expect(screen.getByText('4:05')).toBeInTheDocument();
    });

    it('uses a fallback when the song has no album', () => {
        render(
            <SongRow
                song={{ ...song, album: undefined }}
                onDelete={vi.fn()}
                onEdit={vi.fn()}
            />,
        );

        expect(screen.getByText('Unknown Album')).toBeInTheDocument();
    });

    it('passes the song id to the delete callback', async () => {
        const user = userEvent.setup();
        const onDelete = vi.fn();

        render(<SongRow song={song} onDelete={onDelete} onEdit={vi.fn()} />);
        await user.click(screen.getByRole('button', { name: 'Delete' }));

        expect(onDelete).toHaveBeenCalledWith(1);
    });

    it('saves edited song values', async () => {
        const user = userEvent.setup();
        const onEdit = vi.fn();

        render(<SongRow song={song} onDelete={vi.fn()} onEdit={onEdit} />);
        await user.click(screen.getByRole('button', { name: 'Edit' }));

        const fields = screen.getAllByRole('textbox');
        await user.clear(fields[0]);
        await user.type(fields[0], 'New Title');
        await user.clear(fields[1]);
        await user.type(fields[1], 'New Artist');
        await user.clear(fields[2]);
        await user.type(fields[2], 'New Album');
        fireEvent.change(fields[3], { target: { value: '301' } });
        await user.click(screen.getByRole('button', { name: 'Save' }));

        expect(onEdit).toHaveBeenCalledWith({
            id: 1,
            title: 'New Title',
            artists: 'New Artist',
            album: 'New Album',
            duration: 301,
        });
        expect(screen.queryByRole('button', { name: 'Save' })).not.toBeInTheDocument();
        expect(screen.getByText('Road Song')).toBeInTheDocument();
    });

    it('cancels editing without saving changes', async () => {
        const user = userEvent.setup();
        const onEdit = vi.fn();

        render(<SongRow song={song} onDelete={vi.fn()} onEdit={onEdit} />);
        await user.click(screen.getByRole('button', { name: 'Edit' }));
        await user.clear(screen.getAllByRole('textbox')[0]);
        await user.type(screen.getAllByRole('textbox')[0], 'Discarded Title');
        await user.click(screen.getByRole('button', { name: 'Cancel' }));

        expect(onEdit).not.toHaveBeenCalled();
        expect(screen.getByText('Road Song')).toBeInTheDocument();
        expect(screen.queryByText('Discarded Title')).not.toBeInTheDocument();
    });
});
