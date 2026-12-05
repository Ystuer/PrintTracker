using PrintTracker.Domain.Enums;

namespace PrintTracker.Domain.Materials;

public class OtherProfile : MaterialProfile
{
    public override Material Material => Material.Other;

    public override TemperatureRange NozzleTemp => new(180, 260);

    public override TemperatureRange BedTemp => new(0, 110);

    public override double DensityGramsPerCm3 => 1.2;
    public override IReadOnlyList<string> Tips => 
        ["Check the manufacturer's settings."];
}
