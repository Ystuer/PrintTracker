using Microsoft.AspNetCore.Mvc;
using PrintTracker.Application.Abstractions.Persistence;
using PrintTracker.Application.Filaments;
using PrintTracker.Domain.Entities;
using PrintTracker.Domain.Materials;

namespace PrintTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FilamentsController : ControllerBase
{
    private readonly IFilamentRepository _filaments;
    private readonly IUnitOfWork _unitOfWork;

    public FilamentsController(IFilamentRepository filaments, IUnitOfWork unitOfWork)
    {
        _filaments = filaments;
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FilamentDto>>> GetAll(CancellationToken ct)
    {
        var filaments = await _filaments.GetAllAsync(ct);
        return Ok(filaments.Select(f => f.ToDTO()));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FilamentDto>> GetById([FromRoute] int id, CancellationToken ct)
    {
        var filament = await _filaments.GetByIdAsync(id, ct);
        if (filament == null) return NotFound();
        return Ok(filament.ToDTO());
    }

    [HttpGet("{id}/profile")]
    public async Task<ActionResult<MaterialProfileDto>> GetProfile([FromRoute] int id, CancellationToken ct)
    {
        var filament = await _filaments.GetByIdAsync(id, ct);
        if (filament is null) return NotFound();
        var profile = MaterialProfileFactory.Create(filament.Material);
        return Ok(profile.ToDto(filament));
    }

    [HttpPost]
    public async Task<ActionResult<FilamentDto>> Create(CreateFilamentRequest request, CancellationToken ct)
    {
        var filament = new Filament(request.Brand, request.Color, request.Material, request.SpoolWeightGrams, request.PricePerKg, request.DiameterMm ?? 1.75);
        _filaments.Add(filament);
        await _unitOfWork.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = filament.Id }, filament.ToDTO());
    }
}
