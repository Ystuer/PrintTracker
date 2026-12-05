using PrintTracker.Domain.Enums;

namespace PrintTracker.Domain.Materials;

public class TpuProfile : MaterialProfile
{
    public override Material Material => Material.TPU;

    public override TemperatureRange NozzleTemp => new(210, 230);

    public override TemperatureRange BedTemp => new(40, 60);

    public override double DensityGramsPerCm3 => 1.21;
    public override IReadOnlyList<string> Tips =>
        ["Print slowly (20–30 mm/s).", "Harder on Bowden extruders like the Ender 3 Pro's."];
}
