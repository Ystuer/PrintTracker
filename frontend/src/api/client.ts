import type { Cost, CreateFilamentRequest, CreatePrinterRequest, Filament, MaterialProfile, Printer, PrintJob, PrintJobHistoryEntry, PrintJobStatus } from "./types";

export class ApiError extends Error {
    status: number;

    constructor(message: string, status: number) {
        super(message);
        this.status = status;
    }
}

async function request<T>(path: string, init?: RequestInit): Promise<T> {
    const response = await fetch(path, init);

    if (!response.ok) {
        const problem = await response.json().catch(() => null);
        throw new ApiError(
            problem?.detail ?? problem?.title ?? `Request failed (${response.status})`,
            response.status,
        );
    }

    return response.json() as Promise<T>;
}

function postJson(body: unknown): RequestInit {
    return {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(body),
    };
}

export const api = {
    getFilaments: () => request<Filament[]>('/api/filaments'),
    getFilament: (id: number) => request<Filament>(`/api/filaments/${id}`),
    createFilament: (body: CreateFilamentRequest) => request<Filament>('/api/filaments', postJson(body)),
    getPrinters: () => request<Printer[]>('/api/printers'),
    createPrinter: (body: CreatePrinterRequest) => request<Printer>('/api/printers', postJson(body)),
    getPrintJobs: (status?: PrintJobStatus) => request<PrintJob[]>(`/api/printjobs${status ? `?status=${status}` : ''}`),
    getPrintJob: (id: number) => request<PrintJob>(`/api/printjobs/${id}`),
    getHistory: (id: number) => request<PrintJobHistoryEntry[]>(`/api/printjobs/${id}/history`),

    importGcode: (form: FormData) => request<PrintJob>('/api/printjobs/import', { method: 'POST', body: form }),

    startJob: (id: number) => request<PrintJob>(`/api/printjobs/${id}/start`, { method: 'POST' }),
    completeJob: (id: number, body: { actualGrams: number }) => request<PrintJob>(`/api/printjobs/${id}/complete`, postJson(body)),
    failJob: (id: number, body: { reason: string; gramsUsed: number | null }) => request<PrintJob>(`/api/printjobs/${id}/fail`, postJson(body)),

    getCost: (id: number, method: 'filament' | 'electricity') =>
        request<Cost>(`/api/printjobs/${id}/cost?method=${method}`),
    getProfile: (id: number) => request<MaterialProfile>(`/api/filaments/${id}/profile`),
};