using PrintTracker.Application.Costing;
using PrintTracker.Application.Filaments;
using PrintTracker.Application.Printers;
using PrintTracker.Application.PrintJobs;
using PrintTracker.Domain.Enums;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PrintTracker.Tests.Integration;

public class PrintJobsApiTests : IClassFixture<PrintTrackerApiFactory>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _client;

    public PrintJobsApiTests(PrintTrackerApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<FilamentDto> CreateFilamentAsync(double spoolWeightGrams = 1000)
    {
        var response = await _client.PostAsJsonAsync("api/filaments",
            new CreateFilamentRequest("eSun", "Black", Material.PLA, spoolWeightGrams, 19.99m), Json);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<FilamentDto>(Json));
    }

    private async Task<PrinterDto> CreatePrinterAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/printers",
            new CreatePrinterRequest("Test Ender", "Ender 3 Pro", 0.4), Json);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<PrinterDto>(Json))!;
    }

    private async Task<PrintJobDto> CreateJobAsync(int printerId, int filamentId)
    {
        var response = await _client.PostAsJsonAsync("/api/printjobs",
            new CreatePrintJobRequest("Benchy", printerId, filamentId, 15), Json);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<PrintJobDto>(Json))!;
    }

    // Tests

    [Fact]
    public async Task TestDataBaseConnection_ReturnsLive()
    {
        var response = await _client.PostAsync("/health/ready", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CompleteJob_ConsumesFilament()
    {
        // Arrange
        var filament = await CreateFilamentAsync(1000);
        var printer = await CreatePrinterAsync();
        var job = await CreateJobAsync(printer.Id, filament.Id);
        (await _client.PostAsync($"/api/printjobs/{job.Id}/start", null)).EnsureSuccessStatusCode();

        // Act
        var response = await _client.PostAsJsonAsync($"/api/printjobs/{job.Id}/complete",
            new CompletePrintJobRequest(25), Json);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var completed = await response.Content.ReadFromJsonAsync<PrintJobDto>(Json);
        Assert.Equal(PrintJobStatus.Completed, completed!.JobStatus);

        var updatedFilament = await _client.GetFromJsonAsync<FilamentDto>($"/api/filaments/{filament.Id}", Json);
        Assert.Equal(975, updatedFilament!.RemainingWeightGrams);
    }

    [Fact]
    public async Task StartJob_UnknownId_Returns404()
    {
        var response = await _client.PostAsync("/api/printjobs/999999/start", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task StartJob_Twice_Returns409()
    {
        // Arrange
        var filament = await CreateFilamentAsync();
        var printer = await CreatePrinterAsync();
        var job = await CreateJobAsync(printer.Id, filament.Id);
        (await _client.PostAsync($"/api/printjobs/{job.Id}/start", null)).EnsureSuccessStatusCode();

        // Act
        var response = await _client.PostAsync($"/api/printjobs/{job.Id}/start", null);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CreateJob_UnknownPrinter_Returns400()
    {
        // Arrange
        var filament = await CreateFilamentAsync();

        // Act
        var response = await _client.PostAsJsonAsync("/api/printjobs",
            new CreatePrintJobRequest("Benchy", 999999, filament.Id, 15), Json);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task FailJob_WithGramsUsed_ConsumesFilament()
    {
        // Arrange
        var filament = await CreateFilamentAsync(1000);
        var printer = await CreatePrinterAsync();
        var job = await CreateJobAsync(printer.Id, filament.Id);
        (await _client.PostAsync($"/api/printjobs/{job.Id}/start", null)).EnsureSuccessStatusCode();

        // Act
        var response = await _client.PostAsJsonAsync($"/api/printjobs/{job.Id}/fail",
            new FailPrintJobRequest("Spaghetti after layer 40", 30), Json);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var failed = await response.Content.ReadFromJsonAsync<PrintJobDto>(Json);
        Assert.Equal(PrintJobStatus.Failed, failed!.JobStatus);
        Assert.Equal("Spaghetti after layer 40", failed.FailureReason);

        var updatedFilament = await _client.GetFromJsonAsync<FilamentDto>($"/api/filaments/{filament.Id}", Json);
        Assert.Equal(970, updatedFilament!.RemainingWeightGrams);
    }

    [Fact]
    public async Task GetCost_CompletedJob_ReturnsFilamentCost()
    {
        // Arrange: 100 g at 19.99 €/kg = 1.999 → rounded to 2.00
        var filament = await CreateFilamentAsync();
        var printer = await CreatePrinterAsync();
        var job = await CreateJobAsync(printer.Id, filament.Id);
        (await _client.PostAsync($"/api/printjobs/{job.Id}/start", null)).EnsureSuccessStatusCode();
        (await _client.PostAsJsonAsync($"/api/printjobs/{job.Id}/complete",
            new CompletePrintJobRequest(100), Json)).EnsureSuccessStatusCode();

        // Act
        var cost = await _client.GetFromJsonAsync<CostDto>($"/api/printjobs/{job.Id}/cost?method=filament", Json);

        // Assert
        Assert.Equal("filament", cost!.Method);
        Assert.Equal(2.00m, cost.Total);
    }

    [Fact]
    public async Task GetHistory_AfterStartAndFail_ReturnsThreeEntriesInOrder()
    {
        // Arrange
        var filament = await CreateFilamentAsync();
        var printer = await CreatePrinterAsync();
        var job = await CreateJobAsync(printer.Id, filament.Id);
        (await _client.PostAsync($"/api/printjobs/{job.Id}/start", null)).EnsureSuccessStatusCode();
        (await _client.PostAsJsonAsync($"/api/printjobs/{job.Id}/fail",
            new FailPrintJobRequest("Spaghetti after layer 40", 30), Json)).EnsureSuccessStatusCode();

        // Act
        var history = await _client.GetFromJsonAsync<List<PrintJobHistoryEntryDto>>(
            $"/api/printjobs/{job.Id}/history", Json);

        // Assert
        Assert.NotNull(history);
        Assert.Equal(["Created", "Started", "Failed"], history.Select(h => h.Action));
        Assert.Equal("Spaghetti after layer 40 (30 g used)", history[2].Details);
    }

    [Fact]
    public async Task GetHistory_FailedAttempt_IsNotRecorded()
    {
        // Arrange: a job that's still Planned
        var filament = await CreateFilamentAsync();
        var printer = await CreatePrinterAsync();
        var job = await CreateJobAsync(printer.Id, filament.Id);

        // Act: completing without starting is refused (409)
        var response = await _client.PostAsJsonAsync($"/api/printjobs/{job.Id}/complete",
            new CompletePrintJobRequest(25), Json);
        var history = await _client.GetFromJsonAsync<List<PrintJobHistoryEntryDto>>(
            $"/api/printjobs/{job.Id}/history", Json);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(["Created"], history!.Select(h => h.Action));
    }

    [Fact]
    public async Task GetHistory_UnknownJob_Returns404()
    {
        var response = await _client.GetAsync("/api/printjobs/999999/history");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ImportGcode_ValidFile_CreatesPlannedJobWithEstimate()
    {
        // Arrange
        var filament = await CreateFilamentAsync();
        var printer = await CreatePrinterAsync();
        var gcode = """
        G1 X10 Y10
        ; total filament used [g] = 114.03
        ; estimated printing time (normal mode) = 6h 18m 23s
        """;

        using var form = new MultipartFormDataContent
    {
        { new StringContent(gcode), "file", "HotPotCasing.gcode" },
        { new StringContent(printer.Id.ToString()), "printerId" },
        { new StringContent(filament.Id.ToString()), "filamentId" }
    };

        // Act
        var response = await _client.PostAsync("/api/printjobs/import", form);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var job = await response.Content.ReadFromJsonAsync<PrintJobDto>(Json);
        Assert.Equal("HotPotCasing", job!.ModelName);
        Assert.Equal(114.03, job.EstimatedGrams);
        Assert.Equal(new TimeSpan(6, 18, 23), job.EstimatedPrintTime);
        Assert.Equal(PrintJobStatus.Planned, job.JobStatus);
    }

    [Fact]
    public async Task ImportGcode_FileWithoutEstimate_Returns400()
    {
        var filament = await CreateFilamentAsync();
        var printer = await CreatePrinterAsync();

        using var form = new MultipartFormDataContent
    {
        { new StringContent("G1 X10 Y10"), "file", "broken.gcode" },
        { new StringContent(printer.Id.ToString()), "printerId" },
        { new StringContent(filament.Id.ToString()), "filamentId" }
    };

        var response = await _client.PostAsync("/api/printjobs/import", form);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
