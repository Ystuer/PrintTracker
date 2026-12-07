using PrintTracker.Application.Abstractions.Slicing;
using PrintTracker.Domain.Exceptions;
using System.Globalization;
using System.Text.RegularExpressions;

namespace PrintTracker.Infrastructure.Slicing;

public class PrusaSlicerGcodeAdapter : ISlicerEstimateReader
{
    private const string TotalGramsPrefix = "; total filament used [g] =";
    private const string GramsPrefix = "; filament used [g] =";
    private const string TimePrefix = "; estimated printing time (normal mode) =";

    public async Task<PrintEstimate> ReadAsync(Stream gcode, CancellationToken ct = default)
    {
        double? totalGrams = null;
        double? grams = null;
        TimeSpan? printTime = null;

        using var reader = new StreamReader(gcode);
        while (await reader.ReadLineAsync(ct) is { } line)
        {
            if (!line.StartsWith(';'))
                continue;

            if (line.StartsWith(TotalGramsPrefix))
                totalGrams = ParseGrams(ValueAfterEquals(line));
            else if (line.StartsWith(GramsPrefix))
                grams = ParseGrams(ValueAfterEquals(line));
            else if (line.StartsWith(TimePrefix))
                printTime = ParseDuration(ValueAfterEquals(line));
        }

        var result = totalGrams ?? grams
            ?? throw new DomainValidationException("Not a PrusaSlicer G-code file, or the filament estimate is missing.");

        return new PrintEstimate(result, printTime);
    }

    private static string ValueAfterEquals(string line) => line.Split('=', 2)[1].Trim();

    private static double ParseGrams(string value) =>
        value.Split(',')
            .Sum(part => double.Parse(part.Trim(), CultureInfo.InvariantCulture));

    private static TimeSpan ParseDuration(string text)
    {
        var total = TimeSpan.Zero;
        foreach (Match match in Regex.Matches(text, @"(\d+)\s*([dhms])"))
        {
            var value = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
            total += match.Groups[2].Value switch
            {
                "d" => TimeSpan.FromDays(value),
                "h" => TimeSpan.FromHours(value),
                "m" => TimeSpan.FromMinutes(value),
                _ => TimeSpan.FromSeconds(value)
            };
        }
        return total;
    }
}
