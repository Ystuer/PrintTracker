export const euro = new Intl.NumberFormat('nl-BE', { style: 'currency', currency: 'EUR' });

export function formatDuration(span: string | null): string {
    if (!span) return '-';
    const match = /^(?:(\d+)\.)?(\d+):(\d+)/.exec(span);
    if (!match) return span;
    const hours = Number(match[1] ?? 0) * 24 + Number(match[2]);
    return `${hours}h ${Number(match[3])}m`;
}

export function formatDateTime(iso: string | null): string {
    return iso ? new Date(iso).toLocaleString('nl-BE') : '-';
}