import { useQuery } from '@tanstack/react-query';

export function HealthStatus() {
    const { data: ready, isPending, isError } = useQuery({
        queryKey: ['health'],
        queryFn: async () => (await fetch('/health/ready')).ok,
        refetchInterval: 30_000,
        retry: false,
    });

    if (isPending) return <small aria-busy="true">Checking…</small>;

    const ok = !isError && ready;
    return (
        <small style={{ color: ok ? 'var(--pico-ins-color)' : 'var(--pico-del-color)' }}>
            {ok ? 'API and database OK' : 'API or database unreachable'}
        </small>
    );
}