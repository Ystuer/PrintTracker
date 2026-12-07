using PrintTracker.Application.Costing;
using PrintTracker.Domain.Enums;

namespace PrintTracker.Application.PrintJobs;

public interface IPrintJobService
{
    Task<PrintJobDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<PrintJobDto>> GetAllAsync(PrintJobStatus? printJobStatus, CancellationToken ct = default);
    Task<PrintJobDto> CreateAsync(CreatePrintJobRequest request, CancellationToken ct);

    Task<PrintJobDto?> StartAsync(int id, CancellationToken ct = default);
    Task<PrintJobDto?> CompleteAsync(int id, CompletePrintJobRequest request, CancellationToken ct = default);
    Task<PrintJobDto?> FailAsync(int id, FailPrintJobRequest request, CancellationToken ct = default);

    Task<CostDto?> GetCostAsync(int id, string method, CancellationToken ct = default);

    Task<IReadOnlyList<PrintJobHistoryEntryDto>?> GetHistoryAsync(int id, CancellationToken ct = default);

    Task<PrintJobDto> ImportFromGcodeAsync(Stream gcode, string fileName, int printerId, int filamentId, string? modelName, CancellationToken ct = default);
}
