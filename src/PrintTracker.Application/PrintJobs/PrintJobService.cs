using PrintTracker.Application.Abstractions.Persistence;
using PrintTracker.Application.Abstractions.Slicing;
using PrintTracker.Application.Costing;
using PrintTracker.Application.PrintJobs.Commands;
using PrintTracker.Domain.Entities;
using PrintTracker.Domain.Enums;
using PrintTracker.Domain.Exceptions;

namespace PrintTracker.Application.PrintJobs;

public class PrintJobService : IPrintJobService
{
    private readonly IPrintJobRepository _printJobs;
    private readonly IFilamentRepository _filaments;
    private readonly IPrinterRepository _printers;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEnumerable<ICostStrategy> _costStrategies;
    private readonly ISlicerEstimateReader _slicer;

    public PrintJobService(IPrintJobRepository printJobs, IFilamentRepository filaments, IPrinterRepository printers, IUnitOfWork unitOfWork, IEnumerable<ICostStrategy> costStrategies, ISlicerEstimateReader slicer)
    {
        _printJobs = printJobs;
        _filaments = filaments;
        _printers = printers;
        _unitOfWork = unitOfWork;
        _costStrategies = costStrategies;
        _slicer = slicer;
    }

    public Task<PrintJobDto?> CompleteAsync(int id, CompletePrintJobRequest request, CancellationToken ct = default) => ExecuteAsync(id, new CompletePrintJobCommand(request.ActualGrams), ct);

    public async Task<PrintJobDto> CreateAsync(CreatePrintJobRequest request, CancellationToken ct = default)
    {
        var filament = await _filaments.GetByIdAsync(request.FilamentId, ct);
        if (filament is null)
            throw new DomainValidationException($"Filament with ID {request.FilamentId} not found.");

        var printer = await _printers.GetByIdAsync(request.PrinterId, ct);
        if (printer is null)
            throw new DomainValidationException($"Printer with ID {request.PrinterId} not found.");

        var printJob = new PrintJob(request.ModelName, request.PrinterId, request.FilamentId, request.EstimatedGrams, request.EstimatedPrintTime);
        printJob.RecordHistory("Created");
        _printJobs.Add(printJob);
        await _unitOfWork.SaveChangesAsync(ct);

        return printJob.ToDto();
    }

    public Task<PrintJobDto?> FailAsync(int id, FailPrintJobRequest request, CancellationToken ct = default) => ExecuteAsync(id, new FailPrintJobCommand(request.Reason, request.GramsUsed), ct);

    public async Task<IReadOnlyList<PrintJobDto>> GetAllAsync(PrintJobStatus? printJobStatus, CancellationToken ct = default)
    {
        IReadOnlyList<PrintJob> printJobs = printJobStatus.HasValue
            ? await _printJobs.GetByStatusAsync(printJobStatus.Value, ct)
            : await _printJobs.GetAllAsync(ct);
        return printJobs.Select(pj => pj.ToDto()).ToList();
    }

    public async Task<PrintJobDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var printJob = await _printJobs.GetByIdWithDetailsAsync(id, ct);
        if (printJob is null) return null;
        return printJob.ToDto();
    }

    public async Task<CostDto?> GetCostAsync(int id, string method, CancellationToken ct = default)
    {
        var printJob = await _printJobs.GetByIdWithDetailsAsync(id, ct);
        if (printJob is null) return null;

        var costStrategy = _costStrategies.FirstOrDefault(cs => string.Equals(cs.Name, method, StringComparison.OrdinalIgnoreCase));
        if (costStrategy is null) throw new DomainValidationException($"Costing method '{method}' not found. Valid options are: {string.Join(", ", _costStrategies.Select(cs => cs.Name))}.");

        var grams = printJob.ActualGrams ?? printJob.EstimatedGrams;
        if (grams is null) throw new DomainRuleException("No actual or estimated grams known for this job yet.");

        var duration = (printJob.CompletedAt - printJob.StartedAt) ?? printJob.EstimatedPrintTime ?? TimeSpan.Zero;

        var input = new CostInput(grams.Value, printJob.Filament.PricePerKg, duration);
        var total = Math.Round(costStrategy.Calculate(input), 2);

        return new CostDto(costStrategy.Name, total);
    }

    public Task<PrintJobDto?> StartAsync(int id, CancellationToken ct = default) => ExecuteAsync(id, new StartPrintJobCommand(), ct);

    private async Task<PrintJobDto?> ExecuteAsync(int id, IPrintJobCommand command, CancellationToken ct = default)
    {
        var job = await _printJobs.GetByIdWithDetailsAsync(id, ct);
        if (job is null) return null;

        command.Execute(job);
        job.RecordHistory(command.Name, command.Describe());

        await _unitOfWork.SaveChangesAsync(ct);
        return job.ToDto();
    }

    public async Task<IReadOnlyList<PrintJobHistoryEntryDto>?> GetHistoryAsync(int id, CancellationToken ct = default)
    {
        var printjob = await _printJobs.GetByIdWithDetailsAsync(id, ct);
        if (printjob is null) return null;

        return printjob.History
            .OrderBy(h => h.OccurredAt)
            .ThenBy(h => h.Id)
            .Select(h => h.ToDto())
            .ToList();
    }

    public async Task<PrintJobDto> ImportFromGcodeAsync(Stream gcode, string fileName, int printerId, int filamentId, string? modelName, CancellationToken ct = default)
    {
        var estimate = await _slicer.ReadAsync(gcode, ct);

        var name = string.IsNullOrWhiteSpace(modelName)
            ? Path.GetFileNameWithoutExtension(fileName)
            : modelName;

        var request = new CreatePrintJobRequest(name, printerId, filamentId, estimate.Grams, estimate.PrintTime);
        return await CreateAsync(request, ct);
    }
}
