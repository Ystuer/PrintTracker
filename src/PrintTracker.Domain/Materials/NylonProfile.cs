using PrintTracker.Domain.Enums;

namespace PrintTracker.Domain.Materials;

public class NylonProfile : MaterialProfile
{
    public override Material Material => Material.Nylon;
    public override TemperatureRange NozzleTemp => new(240, 260);
    public override TemperatureRange BedTemp => new(70, 90);
    public override double DensityGramsPerCm3 => 1.14;
    public override bool NeedsEnclosure => true;
    public override IReadOnlyList<string> Tips => 
        ["Dry it before printing, it absorbs moisture."];
}
