import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { Link, useParams } from "react-router";
import { api } from "../api/client";
import type { PrintJob } from "../api/types";
import type { FormEvent } from "react";
import { euro, formatDateTime, formatDuration } from "../utils/format";

function CostCell({ id, method, label }: { id: number; method: 'filament' | 'electricity'; label: string }) {
    const cost = useQuery({
        queryKey: ['printjobs', id, 'cost', method],
        queryFn: () => api.getCost(id, method),
    });

    return (
        <div>
            <small>{label}</small>
            <br />
            {cost.isPending ? '…' : cost.isError ? '–' : euro.format(cost.data.total)}
        </div>
    );
}

export function PrintJobDetailPage() {
    const id = Number(useParams().id);
    const queryClient = useQueryClient();

    const job = useQuery({ queryKey: ['printjobs', id], queryFn: () => api.getPrintJob(id) });
    const history = useQuery({ queryKey: ['printjobs', id, 'history'], queryFn: () => api.getHistory(id) });

    const action = useMutation({
        mutationFn: (run: () => Promise<PrintJob>) => run(),
        onSuccess: () => {
            queryClient.invalidateQueries({ queryKey: ['printjobs'] });
            queryClient.invalidateQueries({ queryKey: ['filaments'] });
        },
    });

    function handleComplete(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        const data = new FormData(event.currentTarget);
        action.mutate(() => api.completeJob(id, { actualGrams: Number(data.get('actualGrams')) }));
    }

    function handleFail(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        const data = new FormData(event.currentTarget);
        const grams = data.get('gramsUsed');
        action.mutate(() => api.failJob(id, { reason: String(data.get('reason')), gramsUsed: grams ? Number(grams) : null }),);
    }

    if (job.isPending) return <p aria-busy="true">Loading job...</p>;
    if (job.isError) return <p>Could not load job: {job.error.message}</p>

    const j = job.data;

    return (
        <section>
            <p><Link to="/jobs">Back to print jobs</Link></p>
            <h2>{j.modelName}</h2>

            <article>
                <div className="grid">
                    <div><small>Status</small><br /><strong>{j.jobStatus}</strong></div>
                    <div><small>Estimate</small><br /><strong>{j.estimatedGrams ?? '-'} g · {formatDuration(j.estimatedPrintTime)}</strong></div>
                    <div><small>Started</small><br /><strong>{formatDateTime(j.startedAt)}</strong></div>
                    <div><small>Finished</small><br /><strong>{formatDateTime(j.completedAt)}</strong></div>
                </div>
                {j.actualGrams != null && <p>Used: {j.actualGrams} g</p>}
                {j.failureReason && <p>Failure reason: {j.failureReason}</p>}

                <div className="grid">
                    <CostCell id={id} method="filament" label="Cost: filament" />
                    <CostCell id={id} method="electricity" label="Cost: filament + electricity" />
                </div>
                {j.jobStatus !== 'Completed' && <p><small>Costs are based on the slicer's estimate until the job is completed.</small></p>}
            </article>

            {action.isError && <p role='alert'><mark>{action.error.message}</mark></p>}

            {j.jobStatus === 'Planned' && (
                <button onClick={() => action.mutate(() => api.startJob(id))} aria-busy={action.isPending}>
                    Start print
                </button>
            )}

            {j.jobStatus === 'InProgress' && (
                <div className='grid'>
                    <form onSubmit={handleComplete}>
                        <label>
                            Grams used
                            <input name="actualGrams" type="number" step="0.01" defaultValue={j.estimatedGrams ?? undefined} required />
                        </label>
                        <button type="submit" aria-busy={action.isPending}>Complete</button>
                    </form>
                    <form onSubmit={handleFail}>
                        <label>
                            Reason
                            <input name='reason' placeholder="Spaghetti after layer 40" required />
                        </label>
                        <label>
                            Grams wasted (optional)
                            <input name="gramsUsed" type="number" step="0.01" />
                        </label>
                        <button type="submit" className="secondary" aria-busy={action.isPending}>Mark as failed</button>
                    </form>
                </div>
            )}

            <h3>History</h3>
            {history.isPending ? (
                <p aria-busy="true">Loading history...</p>
            ) : history.isError ? (
                <p>Could not load history.</p>
            ) : (
                <table>
                    <tbody>
                        {history.data.map((h, i) => (
                            <tr key={i}>
                                <td>{formatDateTime(h.occurredAt)}</td>
                                <td><strong>{h.action}</strong></td>
                                <td>{h.details ?? ''}</td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            )}
        </section>
    );
}