using PrintTracker.Domain.Enums;

namespace PrintTracker.Domain.Materials;

public class AbsProfile : MaterialProfile
{
    public override Material Material => Material.ABS;

    public override TemperatureRange NozzleTemp => new(230, 250);

    public override TemperatureRange BedTemp => new(95, 110);

    public override double DensityGramsPerCm3 => 1.04;
    public override bool NeedsEnclosure => true;
    public override IReadOnlyList<string> Tips =>
        ["Wraps without an enclosure.", "Fumes: ventilate."];
}
