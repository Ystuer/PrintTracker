using PrintTracker.Domain.Entities;
using PrintTracker.Domain.Materials;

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
