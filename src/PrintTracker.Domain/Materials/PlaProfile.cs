using PrintTracker.Domain.Enums;

namespace PrintTracker.Domain.Materials;

public class PlaProfile : MaterialProfile
{
    public override Material Material => Material.PLA;

    public override TemperatureRange NozzleTemp => new(195, 200);

    public override TemperatureRange BedTemp => new(50, 65);

    public override double DensityGramsPerCm3 => 1.24;
    public override IReadOnlyList<string> Tips =>
        ["Easiest material to print with.", "Use part cooling at 100%."];
}
