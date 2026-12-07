using Microsoft.AspNetCore.Mvc;
using PrintTracker.Api.Contracts;
using PrintTracker.Application.Costing;
using PrintTracker.Application.PrintJobs;
using PrintTracker.Domain.Enums;

namespace PrintTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PrintJobsController : ControllerBase
{
    private readonly IPrintJobService _service;

    public PrintJobsController(IPrintJobService service)
    {
        _service = service;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PrintJobDto>> GetById([FromRoute] int id, CancellationToken ct)
    {
        var result = await _service.GetByIdAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("{id}/cost")]
    public async Task<ActionResult<CostDto>> GetCost([FromRoute] int id, [FromQuery] string method = "filament", CancellationToken ct = default)
    {
        var result = await _service.GetCostAsync(id, method, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PrintJobDto>>> GetAll([FromQuery] PrintJobStatus? status, CancellationToken ct)
    {
        return Ok(await _service.GetAllAsync(status, ct));
    }

    [HttpPost]
    public async Task<ActionResult<PrintJobDto>> Create(CreatePrintJobRequest request, CancellationToken ct)
    {
        var result = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPost("{id}/start")]
    public async Task<ActionResult<PrintJobDto>> Start([FromRoute] int id, CancellationToken ct)
    {
        var result = await _service.StartAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("{id}/complete")]
    public async Task<ActionResult<PrintJobDto>> Complete([FromRoute] int id, [FromBody] CompletePrintJobRequest request, CancellationToken ct)
    {
        var result = await _service.CompleteAsync(id, request, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("{id}/fail")]
    public async Task<ActionResult<PrintJobDto>> Fail([FromRoute] int id, FailPrintJobRequest request, CancellationToken ct)
    {
        var result = await _service.FailAsync(id, request, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("{id}/history")]
    public async Task<ActionResult<IEnumerable<PrintJobHistoryEntryDto>>> GetHistory(int id, CancellationToken ct)
    {
        var result = await _service.GetHistoryAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("import")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<PrintJobDto>> Import([FromForm] ImportGcodeRequest request, CancellationToken ct)
    {
        await using var stream = request.File.OpenReadStream();

        var result = await _service.ImportFromGcodeAsync(stream, request.File.FileName, request.PrinterId, request.FilamentId, request.ModelName, ct);

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
}
