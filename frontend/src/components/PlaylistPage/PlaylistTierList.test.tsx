import { cleanup, fireEvent, render, screen, waitFor } from '@testing-library/react';
import { afterEach, describe, expect, it, vi } from 'vitest';
import type { Song } from '../../types/Song';
import PlaylistTierList from './PlaylistTierList';

const songs: Song[] = [
    {
        id: 1,
        title: 'Unrated Song',
        artists: 'Artist One',
        duration: 180,
        tier: null,
    },
    {
        id: 2,
        title: 'A Tier Song',
        artists: 'Artist Two',
        duration: 200,
        tier: 'A',
    },
];

describe('PlaylistTierList', () => {
    afterEach(() => {
        cleanup();
    });

    it('moves a dragged song into the dropped-on tier', async () => {
        const onTierChange = vi.fn().mockResolvedValue(undefined);
        const onTierClear = vi.fn().mockResolvedValue(undefined);
        const source = renderTierList(onTierChange, onTierClear)
            .getByText('Unrated Song')
            .closest('.playlist-song-row');
        const target = screen.getByRole('heading', { name: 'S' }).closest('.playlist-tier');
        const dataTransfer = {
            effectAllowed: '',
            dropEffect: '',
            getData: vi.fn().mockReturnValue('1'),
            setData: vi.fn(),
        };

        expect(source).not.toBeNull();
        expect(target).not.toBeNull();

        fireEvent.dragStart(source!, { dataTransfer });
        fireEvent.dragOver(target!, { dataTransfer });
        fireEvent.drop(target!, { dataTransfer });

        await waitFor(() => {
            expect(onTierChange).toHaveBeenCalledWith(1, 'S');
        });
        expect(onTierClear).not.toHaveBeenCalled();
    });
});

function renderTierList(
    onTierChange: (id: number, tier: 'S' | 'A' | 'B' | 'C' | 'D' | 'F') => Promise<void>,
    onTierClear: (id: number) => Promise<void>,
) {
    return render(
        <PlaylistTierList
            songs={songs}
            onDelete={vi.fn()}
            onTierChange={onTierChange}
            onTierClear={onTierClear}
        />,
    );
}
