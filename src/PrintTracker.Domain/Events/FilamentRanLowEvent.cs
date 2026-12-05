namespace PrintTracker.Domain.Events;

public record FilamentRanLowEvent(
    int FilamentId,
    string Brand,
    string Color,
    double RemainingWeightGrams
    ) : IDomainEvent;
