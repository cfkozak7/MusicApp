import { useLayoutEffect, useRef, useState, type ReactNode } from 'react';
import { getFirstRowCount } from './tierRowLayout';

export default function TierSongRows({ children, label }: { children: ReactNode[]; label: string }) {
    const container = useRef<HTMLDivElement>(null);
    const [firstRowCount, setFirstRowCount] = useState(children.length);

    useLayoutEffect(() => {
        const element = container.current;
        if (!element) return;
        function measure() {
            if (!element || element.clientWidth === 0) return;
            if (getComputedStyle(element).getPropertyValue('--tier-song-rows').trim() === '1') {
                setFirstRowCount(children.length);
                return;
            }
            const cards = Array.from(element.querySelectorAll<HTMLElement>('.playlist-song-row'));
            const widths = cards.map((card) => card.getBoundingClientRect().width);
            setFirstRowCount(getFirstRowCount(widths, element.clientWidth));
        }
        measure();
        const observer = typeof ResizeObserver !== 'undefined' ? new ResizeObserver(measure) : null;
        observer?.observe(element);
        window.addEventListener('resize', measure);
        return () => {
            observer?.disconnect();
            window.removeEventListener('resize', measure);
        };
    }, [children]);

    const split = Math.max(1, firstRowCount);
    return <div ref={container} className="playlist-tier-songs" tabIndex={0} role="region" aria-label={label}>
        {children.length === 0 ? <p className="playlist-tier-empty">Drop songs here</p> : <>
            <div className="playlist-tier-song-strip">{children.slice(0, split)}</div>
            {children.length > split && <div className="playlist-tier-song-strip">{children.slice(split)}</div>}
        </>}
    </div>;
}
