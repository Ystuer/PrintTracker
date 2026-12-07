namespace PrintTracker.Domain.Entities;

public class PrintJobHistoryEntry
{
    public int Id { get; private set; }
    public int PrintJobId { get; private set; }
    public string Action { get; private set; }
    public string? Details { get; private set; }
    public DateTime OccurredAt { get; private set; }

    public PrintJobHistoryEntry(string action, string? details)
    {
        Action = action;
        Details = details;
        OccurredAt = DateTime.UtcNow;
    }
}
