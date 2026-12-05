using PrintTracker.Domain.Enums;

namespace PrintTracker.Domain.Materials;

public class PetgProfile : MaterialProfile
{
    public override Material Material => Material.PETG;

    public override TemperatureRange NozzleTemp => new(230, 250);

    public override TemperatureRange BedTemp => new(70, 85);

    public override double DensityGramsPerCm3 => 1.27;
    public override IReadOnlyList<string> Tips =>
        ["Strings easily.", "Lower the cooling."];
}
