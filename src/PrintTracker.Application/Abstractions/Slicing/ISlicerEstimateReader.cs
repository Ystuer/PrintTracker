namespace PrintTracker.Application.Abstractions.Slicing;

public record PrintEstimate(double Grams, TimeSpan? PrintTime);

public interface ISlicerEstimateReader
{
    Task<PrintEstimate> ReadAsync(Stream gcode, CancellationToken ct = default);
}
