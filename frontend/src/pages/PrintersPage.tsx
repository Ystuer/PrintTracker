import type { FormEvent } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { api } from '../api/client';

export function PrintersPage() {
    const queryClient = useQueryClient();
    const { data: printers, isPending, isError, error } = useQuery({
        queryKey: ['printers'],
        queryFn: api.getPrinters,
    });

    const mutation = useMutation({
        mutationFn: api.createPrinter,
        onSuccess: () => queryClient.invalidateQueries({ queryKey: ['printers'] }),
    });

    function handleSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        const form = event.currentTarget;
        const data = new FormData(form);

        mutation.mutate(
            {
                name: String(data.get('name')),
                model: String(data.get('model')),
                nozzleDiameterMm: Number(data.get('nozzleDiameterMm')),
            },
            { onSuccess: () => form.reset() },
        );
    }

    if (isPending) return <p aria-busy="true">Loading printers…</p>;
    if (isError) return <p>Could not load printers: {error.message}</p>;

    return (
        <section>
            <h2>Printers</h2>
            <table>
                <thead>
                    <tr>
                        <th>Name</th>
                        <th>Model</th>
                        <th>Nozzle</th>
                    </tr>
                </thead>
                <tbody>
                    {printers.map((p) => (
                        <tr key={p.id}>
                            <td>{p.name}</td>
                            <td>{p.model}</td>
                            <td>{p.nozzleDiameterMm} mm</td>
                        </tr>
                    ))}
                </tbody>
            </table>

            <details>
                <summary>Add a printer</summary>
                <form onSubmit={handleSubmit}>
                    <div className="grid">
                        <label>
                            Name
                            <input name="name" required />
                        </label>
                        <label>
                            Model
                            <input name="model" placeholder="Ender 3 Pro" required />
                        </label>
                        <label>
                            Nozzle (mm)
                            <input name="nozzleDiameterMm" type="number" step="0.1" defaultValue={0.4} required />
                        </label>
                    </div>

                    {mutation.isError && <p role="alert"><mark>{mutation.error.message}</mark></p>}

                    <button type="submit" aria-busy={mutation.isPending} disabled={mutation.isPending}>
                        Add printer
                    </button>
                </form>
            </details>
        </section>
    );
}