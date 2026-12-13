import { useMutation, useQueryClient } from "@tanstack/react-query";
import { api } from "../api/client";
import type { FormEvent } from "react";
import { MATERIALS, type Material } from "../api/types";

export function AddFilamentForm() {
    const queryClient = useQueryClient();

    const mutation = useMutation({
        mutationFn: api.createFilament,
        onSuccess: () => queryClient.invalidateQueries({ queryKey: ['filaments'] }),
    });

    function handleSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        const form = event.currentTarget;
        const data = new FormData(form);

        mutation.mutate({
            brand: String(data.get('brand')),
            color: String(data.get('color')),
            material: data.get('material') as Material,
            spoolWeightGrams: Number(data.get('spoolWeightGrams')),
            pricePerKg: Number(data.get('pricePerKg')),
            diameterMm: Number(data.get('diameterMm')),
        },
            { onSuccess: () => form.reset }
        );
    }

    return (
        <details>
            <summary>Add a spool</summary>
            <form onSubmit={handleSubmit}>
                <div className='grid'>
                    <label>
                        Brand
                        <input name="brand" required />
                    </label>
                    <label>
                        Color
                        <input name="color" required />
                    </label>
                    <label>
                        Material
                        <select name="material" defaultValue="PLA">
                            {MATERIALS.map((m) => <option key={m}>{m}</option>)}
                        </select>
                    </label>
                    <label>
                        Diameter
                        <select name="diameterMm" defaultValue="1.75">
                            <option value="1.75">1.75 mm</option>
                            <option value="2.85">2.85 mm</option>
                        </select>
                    </label>
                </div>
                <div className="grid">
                    <label>
                        Spool weight (g)
                        <input name="spoolWeightGrams" type="number" defaultValue={1000} required />
                    </label>
                    <label>
                        Price per kg (€)
                        <input name="pricePerKg" type="number" step="0.01" required />
                    </label>
                </div>

                {mutation.isError && <p role="alert"><mark>{mutation.error.message}</mark></p>}

                <button type="submit" aria-busy={mutation.isPending} disabled={mutation.isPending}>
                    Add spool
                </button>
            </form>
        </details>
    )
}