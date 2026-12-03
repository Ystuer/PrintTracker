using PrintTracker.Domain.Entities;

namespace PrintTracker.Application.Filaments;

public static class FilamentMappings
{
    public static FilamentDTO ToDTO(this Filament filament)
    {
        return new FilamentDTO(
            filament.Id,
            filament.Brand,
            filament.Color,
            filament.Material,
            filament.DiameterMm,
            filament.SpoolWeightGrams,
            filament.RemainingWeightGrams,
            filament.PricePerKg
        );
    }
}
