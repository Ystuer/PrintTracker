import { useState } from "react";
import { STATUSES, type PrintJobStatus } from "../api/types";
import { useQuery } from "@tanstack/react-query";
import { api } from "../api/client";
import { ImportGcodeForm } from "../components/ImportGcodeForm";
import { Link } from "react-router";
import { formatDuration } from "../utils/format";

export function PrintJobsPage() {
    const [status, setStatus] = useState<PrintJobStatus | ''>('');

    const { data: jobs, isPending, isError, error } = useQuery({
        queryKey: ['printjobs', { status }],
        queryFn: () => api.getPrintJobs(status || undefined)
    });

    return (
        <section>
            <h2>Print Jobs</h2>
            <ImportGcodeForm />

            <label>
                Show
                <select value={status} onChange={(e) => setStatus(e.target.value as PrintJobStatus || '')}>
                    <option value="">All Jobs</option>
                    {STATUSES.map((s) => <option key={s}>{s}</option>)}
                </select>
            </label>

            {isPending ? (
                <p aria-busy="true">Loading jobs...</p>
            ) : isError ? (
                <p>Could not load jobs: {error.message}</p>
            ) : (
                <table>
                    <thead>
                        <tr>
                            <th>Model</th>
                            <th>Status</th>
                            <th>Estimate</th>
                            <th>Actual</th>
                        </tr>
                    </thead>
                    <tbody>
                        {jobs.map((job) => (
                            <tr key={job.id}>
                                <td><Link to={`/jobs/${job.id}`}>{job.modelName}</Link></td>
                                <td>{job.jobStatus}</td>
                                <td>{job.estimatedGrams ?? '-'} g · {formatDuration(job.estimatedPrintTime)}</td>
                                <td>{job.actualGrams != null ? `${job.actualGrams} g` : '-'}</td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            )}
        </section>
    );
}