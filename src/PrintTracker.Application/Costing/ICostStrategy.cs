namespace PrintTracker.Application.Costing;

public record CostInput(double Grams, decimal PricePerKg, TimeSpan Duration);
public interface ICostStrategy
{
    string Name { get; }
    decimal Calculate(CostInput input);
}
