namespace PrintTracker.Application.Costing;

public class FilamentOnlyCostStrategy : ICostStrategy
{
    public string Name => "filament";
    public decimal Calculate(CostInput input) => (decimal)(input.Grams / 1000.0) * input.PricePerKg;
}
