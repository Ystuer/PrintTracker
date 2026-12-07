namespace PrintTracker.Application.PrintJobs;

public record PrintJobHistoryEntryDto(string Action, string? Details, DateTime OccurredAt);
