using PrintTracker.Domain.Entities;
using PrintTracker.Domain.Enums;

namespace PrintTracker.Tests.Domain.Builders;

public class FilamentBuilder
{
    private string _brand = "eSun";
    private string _color = "Black";
    private Material _material = Material.PLA;
    private double _spoolWeightGrams = 1000;
    private decimal _pricePerKg = 19.99m;
    private double _diameterMm = 1.75;
    private double? _remainingGrams;

    public FilamentBuilder WithBrand(string brand) { _brand = brand; return this; }
    public FilamentBuilder WithMaterial(Material material) { _material = material; return this; }
    public FilamentBuilder WithSpoolWeight(double grams) { _spoolWeightGrams = grams; return this; }
    public FilamentBuilder WithPricePerKg(decimal price) { _pricePerKg = price; return this; }
    public FilamentBuilder WithRemaining(double grams) { _remainingGrams = grams; return this; }

    public Filament Build()
    {
        var filament = new Filament(_brand, _color, _material, _spoolWeightGrams, _pricePerKg, _diameterMm);

        // A partly used spool: consume the difference, then forget the events that caused
        if (_remainingGrams is double remaining && remaining < _spoolWeightGrams)
        {
            filament.Consume(_spoolWeightGrams - remaining);
            filament.ClearDomainEvents();
        }

        return filament;
    }
}
