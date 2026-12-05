using PrintTracker.Domain.Enums;
using PrintTracker.Domain.Materials;

namespace PrintTracker.Application.Filaments;

public record MaterialProfileDto(
    Material Material,
    TemperatureRange NozzleTemp,
    TemperatureRange BedTemp,
    double DensityGramsPerCm3,
    bool NeedsEnclosure,
    IReadOnlyList<string> Tips,
    double RemainingMeters
    );
