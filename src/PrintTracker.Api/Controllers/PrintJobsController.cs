using Microsoft.AspNetCore.Mvc;
using PrintTracker.Application.Abstractions.Persistence;
using PrintTracker.Application.Costing;
using PrintTracker.Application.PrintJobs;
using PrintTracker.Domain.Entities;
using PrintTracker.Domain.Enums;

namespace PrintTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PrintJobsController : ControllerBase
{
    private readonly IPrintJobRepository _printJobs;
    private readonly IFilamentRepository _filaments;
    private readonly IPrinterRepository _printers;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEnumerable<ICostStrategy> _costStrategies;

    public PrintJobsController(IPrintJobRepository printJobs, IFilamentRepository filaments, IPrinterRepository printers, IUnitOfWork unitOfWork, IEnumerable<ICostStrategy> costStrategies)
    {
        _printJobs = printJobs;
        _filaments = filaments;
        _printers = printers;
        _unitOfWork = unitOfWork;
        _costStrategies = costStrategies;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PrintJobDto>> GetById([FromRoute] int id, CancellationToken ct)
    {
        var printJob = await _printJobs.GetByIdWithDetailsAsync(id, ct);
        if (printJob is null) return NotFound();
        return Ok(printJob.ToDto());
    }

    [HttpGet("{id}/cost")]
    public async Task<ActionResult<CostDto>> GetCost( [FromRoute] int id, [FromQuery] string method = "filament", CancellationToken ct = default )
    {
        var printJob = await _printJobs.GetByIdWithDetailsAsync(id, ct);
        if (printJob is null) return NotFound();

        var costStrategy = _costStrategies.FirstOrDefault(cs => string.Equals(cs.Name, method, StringComparison.OrdinalIgnoreCase));
        if (costStrategy is null) return Problem(detail: $"Costing method '{method}' not found. Valid options are: {string.Join(", ", _costStrategies.Select(cs => cs.Name))}.", statusCode: 400);

        var grams = printJob.ActualGrams ?? printJob.EstimatedGrams;
        if (grams is null) return Problem(detail: "No actual or estimated grams known for this job yet.", statusCode: 400);

        var duration = (printJob.CompletedAt - printJob.StartedAt) ?? TimeSpan.Zero;
        
        var input = new CostInput(grams.Value, printJob.Filament.PricePerKg, duration);
        var total = Math.Round(costStrategy.Calculate(input), 2);

        return Ok(new CostDto(costStrategy.Name, total));
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PrintJobDto>>> GetAll([FromQuery] PrintJobStatus? status, CancellationToken ct)
    {
        IReadOnlyList<PrintJob> printJobs = status.HasValue 
            ? await _printJobs.GetByStatusAsync(status.Value, ct) 
            : await _printJobs.GetAllAsync(ct);
        return Ok(printJobs.Select(pj => pj.ToDto()));
    }

    [HttpPost]
    public async Task<ActionResult<PrintJobDto>> Create(PrintJobRequests request, CancellationToken ct)
    {
        var filament = await _filaments.GetByIdAsync(request.FilamentId, ct);
        if (filament == null) 
            return Problem(detail:$"Filament with ID {request.FilamentId} not found.", statusCode: 400);
        
        var printer = await _printers.GetByIdAsync(request.PrinterId, ct);
        if (printer == null) 
            return Problem(detail:$"Printer with ID {request.PrinterId} not found.", statusCode: 400);
        
        var printJob = new PrintJob(request.ModelName, request.PrinterId, request.FilamentId, request.EstimatedGrams);
        _printJobs.Add(printJob);
        await _unitOfWork.SaveChangesAsync(ct);
        
        return CreatedAtAction(nameof(GetById), new { id = printJob.Id }, printJob.ToDto());
    }

    [HttpPost("{id}/start")]
    public async Task<ActionResult<PrintJobDto>> Start([FromRoute] int id, CancellationToken ct)
    {
        var printJob = await _printJobs.GetByIdAsync(id, ct);
        if (printJob is null) 
            return NotFound();
        
        printJob.Start();
        await _unitOfWork.SaveChangesAsync(ct);
        
        return Ok(printJob.ToDto());
    }

    [HttpPost("{id}/complete")]
    public async Task<ActionResult<PrintJobDto>> Complete([FromRoute] int id, [FromBody] CompletePrintJobRequest request, CancellationToken ct)
    {
        var printJob = await _printJobs.GetByIdWithDetailsAsync(id, ct);
        if (printJob is null) 
            return NotFound();
        
        printJob.Complete(request.ActualGrams);
        printJob.Filament.Consume(request.ActualGrams);
       
        await _unitOfWork.SaveChangesAsync(ct);
        
        return Ok(printJob.ToDto());
    }

    [HttpPost("{id}/fail")]
    public async Task<ActionResult<PrintJobDto>> Fail([FromRoute] int id, FailPrintJobRequest request, CancellationToken ct)
    {
        var printJob = await _printJobs.GetByIdWithDetailsAsync(id, ct);
        if (printJob is null) 
            return NotFound();

        printJob.Fail(request.Reason);

        if (request.GramsUsed is > 0)
            printJob.Filament.Consume(request.GramsUsed.Value);
        
        await _unitOfWork.SaveChangesAsync(ct);
        
        return Ok(printJob.ToDto());
    }
}
