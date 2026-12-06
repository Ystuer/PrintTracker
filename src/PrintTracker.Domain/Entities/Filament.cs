using PrintTracker.Domain.Common;
using PrintTracker.Domain.Enums;
using PrintTracker.Domain.Events;

namespace PrintTracker.Domain.Entities;

public class Filament : Entity
{
    public const double LowStockThresholdGrams = 100;

    public int Id { get; private set; }
    public string Brand { get; private set; }
    public string Color { get; private set; }
    public Material Material { get; private set; }
    public double DiameterMm { get; private set; }
    public const double DefaultDiameterMm = 1.75;
    public double SpoolWeightGrams { get; private set; }
    public double RemainingWeightGrams { get; private set; }
    public decimal PricePerKg { get; private set; }

    public Filament(string brand, string color, Material material, double spoolWeightGrams, decimal pricePerKg, double diameterMm = DefaultDiameterMm)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(brand);
        ArgumentException.ThrowIfNullOrWhiteSpace(color);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(spoolWeightGrams);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pricePerKg);
        if (diameterMm is not (1.75 or 2.85))
            throw new ArgumentOutOfRangeException("Diameter must be either 1.75 or 2.85.", nameof(diameterMm));

        Brand = brand;
        Color = color;
        Material = material;
        SpoolWeightGrams = spoolWeightGrams;
        RemainingWeightGrams = spoolWeightGrams;
        PricePerKg = pricePerKg;
        DiameterMm = diameterMm;
    }

    public bool IsLow(double thresholdGrams)
    {
        if (thresholdGrams <= 0)
            throw new ArgumentOutOfRangeException("Threshold grams must be a positive value.", nameof(thresholdGrams));
        if (RemainingWeightGrams < thresholdGrams) return true; return false;
    }

    public void Consume(double grams)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(grams);
        if (grams > RemainingWeightGrams)
            throw new InvalidOperationException("Cannot consume more filament than is remaining.");

        var wasLow = IsLow(LowStockThresholdGrams);

        RemainingWeightGrams -= grams;

        var isLowNow = IsLow(LowStockThresholdGrams);
        
        if(!wasLow && isLowNow)
            Raise(new FilamentRanLowEvent(Id, Brand, Color, RemainingWeightGrams));
    }

    public decimal CostFor(double grams)
    {
        if (grams <= 0)
            throw new ArgumentOutOfRangeException("Grams must be a positive value.", nameof(grams));
        return PricePerKg * (decimal)(grams / 1000.0);
    }
}
