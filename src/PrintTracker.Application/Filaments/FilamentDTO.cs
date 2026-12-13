using PrintTracker.Domain.Enums;

namespace PrintTracker.Application.Filaments;

public record FilamentDto
(
    int Id,
    string Brand,
    string Color,
    Material Material,
    double DiameterMm,
    double SpoolWeightGrams,
    double RemainingWeightGrams,
    decimal PricePerKg,
    bool IsLow
);
