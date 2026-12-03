using PrintTracker.Domain.Enums;

namespace PrintTracker.Application.Filaments;

public record CreateFilamentRequest
(
    string Brand,
    string Color,
    Material Material,
    double SpoolWeightGrams,
    decimal PricePerKg,
    double? DiameterMm = null
);
