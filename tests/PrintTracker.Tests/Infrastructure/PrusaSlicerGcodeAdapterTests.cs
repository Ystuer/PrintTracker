using System.Text;
using PrintTracker.Domain.Exceptions;
using PrintTracker.Infrastructure.Slicing;

namespace PrintTracker.Tests.Infrastructure;

public class PrusaSlicerGcodeAdapterTests
{
    private readonly PrusaSlicerGcodeAdapter _adapter = new();

    private static Stream ToStream(string content) => new MemoryStream(Encoding.UTF8.GetBytes(content));

    [Fact]
    public async Task ReadAsync_ValidFile_ReturnsGramsAndTime()
    {
        var gcode = """
            G1 X10 Y10
            ; total filament used [g] = 3.69
            ; estimated printing time (normal mode) = 1h 2m 3s
            """;

        var estimate = await _adapter.ReadAsync(ToStream(gcode));

        Assert.Equal(3.69, estimate.Grams);
        Assert.Equal(new TimeSpan(1, 2, 3), estimate.PrintTime);
    }

    [Fact]
    public async Task ReadAsync_NoGramsLine_Throws()
    {
        var gcode = """
            G1 X10 Y10
            ; estimated printing time (normal mode) = 1h 2m 3s
            """;

        await Assert.ThrowsAsync<DomainValidationException>(() => _adapter.ReadAsync(ToStream(gcode)));
    }

    [Fact]
    public async Task ReadAsync_NoTimeLine_ReturnsNullTime()
    {
        var gcode = "; total filament used [g] = 12.5";

        var estimate = await _adapter.ReadAsync(ToStream(gcode));

        Assert.Equal(12.5, estimate.Grams);
        Assert.Null(estimate.PrintTime);
    }

    [Fact]
    public async Task ReadAsync_TimeWithDays_ParsesAllParts()
    {
        var gcode = """
            ; total filament used [g] = 250
            ; estimated printing time (normal mode) = 1d 2h 0m 5s
            """;

        var estimate = await _adapter.ReadAsync(ToStream(gcode));

        Assert.Equal(new TimeSpan(1, 2, 0, 5), estimate.PrintTime);
    }

    [Fact]
    public async Task ReadAsync_OnlyPerExtruderLine_SumsExtruders()
    {
        var gcode = "; filament used [g] = 3.69, 1.20";

        var estimate = await _adapter.ReadAsync(ToStream(gcode));

        Assert.Equal(4.89, estimate.Grams, precision: 2);
    }

    [Fact]
    public async Task ReadAsync_RealPrusaSlicerFile_ReturnsEstimate()
    {
        // Last lines of HotPotCasing.gcode (PrusaSlicer 2.9.4)
        var gcode = """
        G1 X120.5 Y95.3 E0.0421
        ; filament used [mm] = 38232.92
        ; filament used [cm3] = 91.96
        ; filament used [g] = 114.03
        ; filament cost = 2.28
        ; total filament used [g] = 114.03
        ; total filament cost = 2.28
        ; total filament used for wipe tower [g] = 0.00
        ; estimated printing time (normal mode) = 6h 18m 23s
        ; estimated first layer printing time (normal mode) = 10m 34s
        """;

        var estimate = await _adapter.ReadAsync(ToStream(gcode));

        Assert.Equal(114.03, estimate.Grams);
        Assert.Equal(new TimeSpan(6, 18, 23), estimate.PrintTime);
    }
}