import { cleanup, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, describe, expect, it, vi } from 'vitest';
import SongList from './SongList';

const songs = [
    { id: 1, title: 'Road Song', artists: 'The Travelers', album: 'Open Roads', duration: 245 },
    { id: 2, title: 'Quiet Morning', artists: 'The Stillness', album: 'Daybreak', duration: 180 },
];

function renderSongList(songItems = songs) {
    return render(
        <SongList
            songs={songItems}
            onDeleteSong={vi.fn()}
            onEditSong={vi.fn()}
        />,
    );
}

describe('SongList', () => {
    afterEach(() => {
        cleanup();
        vi.restoreAllMocks();
    });

    it('renders the count and sorts titles without changing the input list', () => {
        const { container } = renderSongList();
        expect(screen.getByText('2 songs')).toBeInTheDocument();
        const titles = Array.from(container.querySelectorAll('.song-title'), element => element.textContent);
        expect(titles).toEqual(['Quiet Morning', 'Road Song']);
        expect(songs.map(song => song.title)).toEqual(['Road Song', 'Quiet Morning']);
    });

    it('filters songs by title case-insensitively', async () => {
        const user = userEvent.setup();

        renderSongList();
        await user.type(screen.getByRole('searchbox', { name: 'Search songs' }), 'ROAD');

        expect(screen.getByText('Road Song')).toBeInTheDocument();
        expect(screen.queryByText('Quiet Morning')).not.toBeInTheDocument();
        await user.clear(screen.getByRole('searchbox', { name: 'Search songs' }));
        await user.type(screen.getByRole('searchbox', { name: 'Search songs' }), 'Workout');

        expect(screen.getByText(/No songs match/)).toBeInTheDocument();
    });

    it('shows an empty-library message when there are no songs', () => {
        renderSongList([]);

        expect(screen.getByText('Your library is empty. Add your first song above.')).toBeInTheDocument();
    });

});
