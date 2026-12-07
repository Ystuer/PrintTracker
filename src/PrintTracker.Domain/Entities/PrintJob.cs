using PrintTracker.Domain.Common;
using PrintTracker.Domain.Enums;
using PrintTracker.Domain.Exceptions;

namespace PrintTracker.Domain.Entities;

public class PrintJob
{
    public int Id { get; private set; }
    public string ModelName { get; private set; }
    public int PrinterId { get; private set; }
    public int FilamentId { get; private set; }
    public double? EstimatedGrams { get; private set; }
    public TimeSpan? EstimatedPrintTime { get; private set; }
    public double? ActualGrams { get; private set; }
    public PrintJobStatus JobStatus { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public string? FailureReason { get; private set; }

    private readonly List<PrintJobHistoryEntry> _history = [];
    public IReadOnlyList<PrintJobHistoryEntry> History => _history;

    public Printer Printer { get; private set; } = null!;
    public Filament Filament { get; private set; } = null!;

    public PrintJob(string modelName, int printerId, int filamentId, double? estimatedGrams, TimeSpan? estimatedPrintTime = null)
    {
        Guard.NotEmpty(modelName);
        Guard.Positive(printerId);
        Guard.Positive(filamentId);
        if (estimatedGrams is not null)
            Guard.Positive(estimatedGrams.Value, nameof(estimatedGrams));
        if (estimatedPrintTime is { } time && time <= TimeSpan.Zero)
            throw new DomainValidationException("estimatedPrintTime must be greater than 0.");

        ModelName = modelName;
        PrinterId = printerId;
        FilamentId = filamentId;
        EstimatedGrams = estimatedGrams;
        EstimatedPrintTime = estimatedPrintTime;
        JobStatus = PrintJobStatus.Planned;
    }

    public void Start()
    {
        if (JobStatus != PrintJobStatus.Planned)
            throw new DomainRuleException("Print job can only be started if it is in the Planned status.");
        JobStatus = PrintJobStatus.InProgress;
        StartedAt = DateTime.UtcNow;
    }

    public void Complete(double actualGrams)
    {
        if (JobStatus != PrintJobStatus.InProgress)
            throw new DomainRuleException("Print job can only be completed if it is in the InProgress status.");
        Guard.Positive(actualGrams);
        ActualGrams = actualGrams;
        JobStatus = PrintJobStatus.Completed;
        CompletedAt = DateTime.UtcNow;
    }

    public void Fail(string failureReason)
    {
        if (JobStatus != PrintJobStatus.InProgress)
            throw new DomainRuleException("Print job can only be failed if it is in the InProgress status.");
        Guard.NotEmpty(failureReason);
        FailureReason = failureReason;
        JobStatus = PrintJobStatus.Failed;
        CompletedAt = DateTime.UtcNow;
    }

    public void RecordHistory(string action, string? details = null)
    {
        _history.Add(new PrintJobHistoryEntry(action, details));
    }
}
