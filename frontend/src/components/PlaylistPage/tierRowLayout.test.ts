import { expect, it } from 'vitest';
import { getFirstRowCount } from './tierRowLayout';

it('keeps short tiers on one row', () => {
    expect(getFirstRowCount([100, 150, 120], 500)).toBe(3);
});

it('fills the first row before using the second when both fit', () => {
    expect(getFirstRowCount([100, 100, 100, 100, 100], 320)).toBe(3);
});

it('extends both rows when a tier needs horizontal scrolling', () => {
    expect(getFirstRowCount(Array(20).fill(100), 320)).toBe(10);
});

it('balances widths rather than just song counts', () => {
    expect(getFirstRowCount([300, 300, 100, 100, 100, 100], 320)).toBe(2);
});

it('handles empty tiers and cards wider than the viewport', () => {
    expect(getFirstRowCount([], 320)).toBe(0);
    expect(getFirstRowCount([600, 100], 320)).toBe(1);
});
