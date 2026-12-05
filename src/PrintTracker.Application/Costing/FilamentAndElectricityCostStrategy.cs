namespace PrintTracker.Application.Costing;

public record ElectricitySettings(double PowerWatts, decimal PricePerKwh);
public class FilamentAndElectricityCostStrategy : ICostStrategy
{
    private readonly ElectricitySettings ElectricitySettings;
    public FilamentAndElectricityCostStrategy(ElectricitySettings electricitySettings)
    {
        ElectricitySettings = electricitySettings;
    }
    public string Name => "electricity";
    public decimal Calculate(CostInput input) => (decimal)(input.Grams / 1000.0) * input.PricePerKg + (decimal)((ElectricitySettings.PowerWatts / 1000.0) * input.Duration.TotalHours) * ElectricitySettings.PricePerKwh;
}
