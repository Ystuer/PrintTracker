export const MATERIALS = ['PLA', 'ABS', 'PETG', 'Nylon', 'TPU', 'Other'] as const;
export const STATUSES = ['Planned', 'InProgress', 'Completed', 'Failed'] as const;
export type Material = (typeof MATERIALS)[number];
export type PrintJobStatus = (typeof STATUSES)[number];

export interface Filament {
    id: number;
    brand: string;
    color: string;
    material: Material;
    diameterMm: number;
    spoolWeightGrams: number;
    remainingWeightGrams: number;
    pricePerKg: number;
    isLow: boolean;
}

export interface CreateFilamentRequest {
    brand: string;
    color: string;
    material: Material;
    spoolWeightGrams: number;
    pricePerKg: number;
    diameterMm?: number;
}

export interface Printer {
    id: number;
    name: string;
    model: string;
    nozzleDiameterMm: number;
}

export interface CreatePrinterRequest {
    name: string;
    model: string;
    nozzleDiameterMm: number;
}

export interface PrintJob {
    id: number;
    modelName: string;
    printerId: number;
    filamentId: number;
    estimatedGrams: number | null;
    estimatedPrintTime: string | null;
    actualGrams: number | null;
    jobStatus: PrintJobStatus;
    startedAt: string | null;
    completedAt: string | null;
    failureReason: string | null;
}

export interface PrintJobHistoryEntry {
    action: string;
    details: string | null;
    occurredAt: string;
}

export interface Cost {
    method: string;
    total: number;
}

export interface MaterialProfile {
    material: Material;
    nozzleTemp: { min: number; max: number };
    bedTemp: { min: number; max: number };
    densityGramsPerCm3: number;
    needsEnclosure: boolean;
    tips: string[];
    remainingMeters: number;
}