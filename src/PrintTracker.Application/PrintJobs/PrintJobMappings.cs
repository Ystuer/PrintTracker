using PrintTracker.Domain.Entities;

namespace PrintTracker.Application.PrintJobs;

public static class PrintJobMappings
{
    public static PrintJobDto ToDto(this PrintJob printJob)
    {
        return new PrintJobDto(
            printJob.Id,
            printJob.ModelName,
            printJob.PrinterId,
            printJob.FilamentId,
            printJob.EstimatedGrams,
            printJob.EstimatedPrintTime,
            printJob.ActualGrams,
            printJob.JobStatus,
            printJob.StartedAt,
            printJob.CompletedAt,
            printJob.FailureReason
        );
    }

    public static PrintJobHistoryEntryDto ToDto(this PrintJobHistoryEntry entry)
    {
        return new PrintJobHistoryEntryDto(
            entry.Action,
            entry.Details,
            entry.OccurredAt
        );
    }
}
