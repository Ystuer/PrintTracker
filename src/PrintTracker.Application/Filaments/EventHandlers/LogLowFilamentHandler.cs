using Microsoft.Extensions.Logging;
using PrintTracker.Application.Abstractions.Events;
using PrintTracker.Domain.Events;

namespace PrintTracker.Application.Filaments.EventHandlers;

public class LogLowFilamentHandler : IDomainEventHandler<FilamentRanLowEvent>
{
    private readonly ILogger _logger;

    public LogLowFilamentHandler(ILogger<LogLowFilamentHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(FilamentRanLowEvent domainEvent, CancellationToken ct = default)
    {
        _logger.LogWarning("Filament {FilamentId} ({Brand} {Color}) is running low: {RemainingGrams} g left",
            domainEvent.FilamentId, domainEvent.Brand, domainEvent.Color, domainEvent.RemainingWeightGrams);
        return Task.CompletedTask;
    }
}
