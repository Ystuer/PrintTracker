using PrintTracker.Domain.Enums;

namespace PrintTracker.Application.PrintJobs;

public record PrintJobDto
(
    int Id,
    string ModelName,
    int PrinterId,
    int FilamentId,
    double? EstimatedGrams,
    TimeSpan? EstimatedPrintTime,
    double? ActualGrams,
    PrintJobStatus JobStatus,
    DateTime? StartedAt,
    DateTime? CompletedAt,
    string? FailureReason
);
