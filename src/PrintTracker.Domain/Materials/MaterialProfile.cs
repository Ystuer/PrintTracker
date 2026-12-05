using PrintTracker.Domain.Enums;

namespace PrintTracker.Domain.Materials;

public record TemperatureRange(int Min, int Max);
public abstract class MaterialProfile
{
    public abstract Material Material { get; }
    public abstract TemperatureRange NozzleTemp { get; }
    public abstract TemperatureRange BedTemp { get; }
    public abstract double DensityGramsPerCm3 { get; }
    public virtual bool NeedsEnclosure => false;
    public virtual IReadOnlyList<string> Tips => [];

    public double LengthMetersFor(double grams, double diameterMm)
    {
        var volumeCm3 = grams / DensityGramsPerCm3;
        var radiusCm = diameterMm / 20.0;
        var areaCm2 = Math.PI * radiusCm * radiusCm;
        return volumeCm3 / areaCm2 / 100;
    }
}
