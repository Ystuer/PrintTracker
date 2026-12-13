import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useNavigate } from "react-router";
import { api } from "../api/client";
import type { FormEvent } from "react";

export function ImportGcodeForm() {
    const queryClient = useQueryClient();
    const navigate = useNavigate();

    const printers = useQuery({ queryKey: ['printers'], queryFn: api.getPrinters });
    const filaments = useQuery({ queryKey: ['filaments'], queryFn: api.getFilaments });

    const mutation = useMutation({
        mutationFn: api.importGcode,
        onSuccess: (job) => {
            queryClient.invalidateQueries({ queryKey: ['printjobs'] });
            navigate(`/jobs/${job.id}`);
        },
    });

    function handleSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        mutation.mutate(new FormData(event.currentTarget));
    }

    return (
        <details open>
            <summary>Plan a job from a G-code file</summary>
            <form onSubmit={handleSubmit}>
                <label>
                    G-code file (PrusaSlicer)<input name="file" type="file" accept=".gcode" required />
                </label>
                <div className="grid">
                    <label>
                        Printer
                        <select name="printerId" required>
                            {printers.data?.map((p) => <option key={p.id} value={p.id}>{p.name}</option>)}
                        </select>
                    </label>
                    <label>
                        Filament
                        <select name="filamentId" required>
                            {filaments.data?.map((f) => <option key={f.id} value={f.id}>{f.brand} {f.color} {f.material} ({Math.round(f.remainingWeightGrams)} g left)</option>)}
                        </select>
                    </label>
                </div>
                <label>
                    Model name (optional, default to the file name)
                    <input name="modelName" />
                </label>

                {mutation.isError && <p role="alert"><mark>{mutation.error.message}</mark></p>}

                <button type="submit" aria-busy={mutation.isPending} disabled={mutation.isPending}>
                    Plan job
                </button>
            </form>
        </details>
    );
}