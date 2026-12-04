using PrintTracker.Domain.Enums;

namespace PrintTracker.Domain.Entities;

public class PrintJob
{
    public int Id { get; private set; }
    public string ModelName { get; private set; }
    public int PrinterId { get; private set; }
    public int FilamentId { get; private set; }
    public double? EstimatedGrams { get; private set; }
    public double? ActualGrams { get; private set; }
    public PrintJobStatus JobStatus { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public string? FailureReason { get; private set; }

    public Printer Printer { get; private set; } = null!;
    public Filament Filament { get; private set; } = null!;

    public PrintJob(string modelName, int printerId, int filamentId, double? estimatedGrams)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(modelName);
        ArgumentOutOfRangeException.ThrowIfNegative(printerId);
        ArgumentOutOfRangeException.ThrowIfNegative(filamentId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(estimatedGrams ?? 0);

        ModelName = modelName;
        PrinterId = printerId;
        FilamentId = filamentId;
        EstimatedGrams = estimatedGrams;
        JobStatus = PrintJobStatus.Planned;
    }

    public void Start()
    {
        if (JobStatus != PrintJobStatus.Planned)
            throw new InvalidOperationException("Print job can only be started if it is in the Planned status.");
        JobStatus = PrintJobStatus.InProgress;
        StartedAt = DateTime.UtcNow;
    }

    public void Complete(double actualGrams)
    {
        if (JobStatus != PrintJobStatus.InProgress)
            throw new InvalidOperationException("Print job can only be completed if it is in the InProgress status.");
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(actualGrams);
        ActualGrams = actualGrams;
        JobStatus = PrintJobStatus.Completed;
        CompletedAt = DateTime.UtcNow;
    }

    public void Fail(string failureReason)
    {
        if (JobStatus != PrintJobStatus.InProgress)
            throw new InvalidOperationException("Print job can only be failed if it is in the InProgress status.");
        ArgumentException.ThrowIfNullOrWhiteSpace(failureReason);
        FailureReason = failureReason;
        JobStatus = PrintJobStatus.Failed;
        CompletedAt = DateTime.UtcNow;
    }
}
