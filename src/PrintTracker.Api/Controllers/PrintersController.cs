using Microsoft.AspNetCore.Mvc;
using PrintTracker.Application.Abstractions.Persistence;
using PrintTracker.Application.Printers;
using PrintTracker.Domain.Entities;

namespace PrintTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PrintersController : ControllerBase
{
    private readonly IPrinterRepository _printers;
    private readonly IUnitOfWork _unitOfWork;

    public PrintersController(IPrinterRepository printers, IUnitOfWork unitOfWork)
    {
        _printers = printers;
        _unitOfWork = unitOfWork;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PrinterDto>> GetById([FromRoute] int id, CancellationToken ct)
    {
        var printer = await _printers.GetByIdAsync(id, ct);
        if (printer == null) return NotFound();
        return Ok(printer.ToDto());
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PrinterDto>>> GetAllAsync(CancellationToken ct)
    {
        var printers = await _printers.GetAllAsync(ct);
        return Ok(printers.Select(p => p.ToDto()));
    }

    [HttpPost]
    public async Task<ActionResult<PrinterDto>> CreateAsync(CreatePrinterRequest request, CancellationToken ct)
    {
        var printer = new Printer(request.Name, request.Model, request.NozzleDiameterMm);
        _printers.Add(printer);
        await _unitOfWork.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = printer.Id }, printer.ToDto());
    }
}
