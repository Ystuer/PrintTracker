namespace PrintTracker.Domain.Entities;

public class Printer
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string Model { get; private set; }
    public double NozzleDiameterMm { get; private set; }

    public Printer(string name, string model, double nozzleDiameterMm)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(model);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(nozzleDiameterMm);

        Name = name;
        Model = model;
        NozzleDiameterMm = nozzleDiameterMm;
    }
}
