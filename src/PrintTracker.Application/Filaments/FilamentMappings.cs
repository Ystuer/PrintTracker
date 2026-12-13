using PrintTracker.Domain.Entities;
using PrintTracker.Domain.Materials;

namespace PrintTracker.Application.Filaments;

public static class FilamentMappings
{
    public static FilamentDto ToDTO(this Filament filament)
    {
        return new FilamentDto(
            filament.Id,
            filament.Brand,
            filament.Color,
            filament.Material,
            filament.DiameterMm,
            filament.SpoolWeightGrams,
            filament.RemainingWeightGrams,
            filament.PricePerKg,
            filament.IsLow(Filament.LowStockThresholdGrams)
        );
    }

    public static MaterialProfileDto ToDto(this MaterialProfile profile, Filament filament)
    {
        return new MaterialProfileDto(
            profile.Material,
            profile.NozzleTemp,
            profile.BedTemp,
            profile.DensityGramsPerCm3,
            profile.NeedsEnclosure,
            profile.Tips,
            Math.Round(profile.LengthMetersFor(filament.RemainingWeightGrams, filament.DiameterMm), 1)
        );
    }
}
