using PrintTracker.Domain.Common;
using PrintTracker.Domain.Enums;
using PrintTracker.Domain.Events;
using PrintTracker.Domain.Exceptions;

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
        Guard.NotEmpty(brand);
        Guard.NotEmpty(color);
        Guard.Positive(spoolWeightGrams);
        Guard.Positive(pricePerKg);
        if (diameterMm is not (1.75 or 2.85))
            throw new DomainValidationException("Diameter must be either 1.75 or 2.85.");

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
        Guard.Positive(thresholdGrams);
        if (RemainingWeightGrams < thresholdGrams) return true; return false;
    }

    public void Consume(double grams)
    {
        Guard.Positive(grams);
        if (grams > RemainingWeightGrams)
            throw new DomainRuleException("Cannot consume more filament than is remaining.");

        var wasLow = IsLow(LowStockThresholdGrams);

        RemainingWeightGrams -= grams;

        var isLowNow = IsLow(LowStockThresholdGrams);

        if (!wasLow && isLowNow)
            Raise(new FilamentRanLowEvent(Id, Brand, Color, RemainingWeightGrams));
    }

    public decimal CostFor(double grams)
    {
        Guard.Positive(grams);
        return PricePerKg * (decimal)(grams / 1000.0);
    }
}
