export function getFirstRowCount(widths: number[], availableWidth: number, gap = 6): number {
    if (widths.length === 0) return 0;
    const prefix = [0];
    for (const width of widths) prefix.push(prefix[prefix.length - 1] + width);
    const rowWidth = (start: number, end: number) =>
        prefix[end] - prefix[start] + Math.max(0, end - start - 1) * gap;

    let firstRowCount = 1;
    while (firstRowCount < widths.length && rowWidth(0, firstRowCount + 1) <= availableWidth) {
        firstRowCount++;
    }
    if (rowWidth(firstRowCount, widths.length) <= availableWidth) return firstRowCount;

    let bestWidth = Infinity;
    for (let split = firstRowCount; split < widths.length; split++) {
        const widestRow = Math.max(rowWidth(0, split), rowWidth(split, widths.length));
        if (widestRow < bestWidth) {
            bestWidth = widestRow;
            firstRowCount = split;
        }
    }
    return firstRowCount;
}
