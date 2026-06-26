using backend.Data;
using backend.dtos;
using backend.models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace backend.controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LoadsController : ControllerBase
{
    private readonly AppDbContext _context;

    public LoadsController(AppDbContext context) { _context = context; }

    [HttpPost]
    public async Task<IActionResult> CreateLoad(CreateLoadDto dto)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdString, out Guid userId)) return Unauthorized();

        var load = new Load
        {
            Title = dto.Title, Description = dto.Description,
            RequiredTruckType = dto.RequiredTruckType,
            PickupCity = dto.PickupCity, PickupCountry = dto.PickupCountry,
            DeliveryCity = dto.DeliveryCity, DeliveryCountry = dto.DeliveryCountry,
            Weight = dto.Weight, Volume = dto.Volume, Price = dto.Price, Currency = dto.Currency,
            PickupDate = dto.PickupDate.ToUniversalTime(), DeliveryDate = dto.DeliveryDate.ToUniversalTime(),
            CreatedById = userId
        };

        _context.Loads.Add(load);
        await _context.SaveChangesAsync();
        return Ok("Marfa a fost publicată cu succes!");
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAllLoads()
    {
        var loads = await _context.Loads.Include(l => l.CreatedBy).OrderByDescending(l => l.CreatedAt)
            .Select(l => new LoadResponseDto {
                Id = l.Id, Title = l.Title, Description = l.Description,
                RequiredTruckType = l.RequiredTruckType,
                PickupCity = l.PickupCity, PickupCountry = l.PickupCountry,
                DeliveryCity = l.DeliveryCity, DeliveryCountry = l.DeliveryCountry,
                Weight = l.Weight, Volume = l.Volume, Price = l.Price, Currency = l.Currency,
                Status = l.Status.ToString(),
                PickupDate = l.PickupDate, DeliveryDate = l.DeliveryDate, CreatedAt = l.CreatedAt,
                ShipperEmail = l.CreatedBy != null ? l.CreatedBy.Email : "Necunoscut",
                ShipperId = l.CreatedById
            }).ToListAsync();
        return Ok(loads);
    }

    [HttpGet("my-loads")]
    public async Task<IActionResult> GetMyLoads()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdString, out Guid userId)) return Unauthorized();

        var loads = await _context.Loads.Include(l => l.CreatedBy)
            .Where(l => l.CreatedById == userId)
            .OrderByDescending(l => l.CreatedAt)
            .Select(l => new LoadResponseDto {
                Id = l.Id, Title = l.Title, Description = l.Description,
                RequiredTruckType = l.RequiredTruckType,
                PickupCity = l.PickupCity, PickupCountry = l.PickupCountry,
                DeliveryCity = l.DeliveryCity, DeliveryCountry = l.DeliveryCountry,
                Weight = l.Weight, Volume = l.Volume, Price = l.Price, Currency = l.Currency,
                Status = l.Status.ToString(),
                PickupDate = l.PickupDate, DeliveryDate = l.DeliveryDate, CreatedAt = l.CreatedAt,
                ShipperEmail = l.CreatedBy != null ? l.CreatedBy.Email : "Necunoscut"
            }).ToListAsync();
        return Ok(loads);
    }

    // PUT api/loads/{id} — editare marfă (doar proprietarul)
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateLoad(Guid id, UpdateLoadDto dto)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdString, out Guid userId)) return Unauthorized();

        var load = await _context.Loads.FindAsync(id);
        if (load == null) return NotFound("Marfa nu a fost găsită.");
        if (load.CreatedById != userId) return Forbid();

        load.Title = dto.Title;
        load.Description = dto.Description;
        load.RequiredTruckType = dto.RequiredTruckType;
        load.PickupCity = dto.PickupCity;
        load.PickupCountry = dto.PickupCountry;
        load.DeliveryCity = dto.DeliveryCity;
        load.DeliveryCountry = dto.DeliveryCountry;
        load.Weight = dto.Weight;
        load.Volume = dto.Volume;
        load.Price = dto.Price;
        load.Currency = dto.Currency;
        load.PickupDate = dto.PickupDate.ToUniversalTime();
        load.DeliveryDate = dto.DeliveryDate.ToUniversalTime();
        load.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok("Marfa a fost actualizată cu succes!");
    }

    // PATCH api/loads/{id}/status — schimbare status (doar proprietarul)
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateLoadStatus(Guid id, UpdateLoadStatusDto dto)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdString, out Guid userId)) return Unauthorized();

        var load = await _context.Loads.FindAsync(id);
        if (load == null) return NotFound("Marfa nu a fost găsită.");
        if (load.CreatedById != userId) return Forbid();

        if (!Enum.TryParse<LoadStatus>(dto.Status, true, out var newStatus))
            return BadRequest("Status invalid. Valori acceptate: OPEN, IN_NEGOTIATION, ASSIGNED, COMPLETED, CANCELLED");

        load.Status = newStatus;
        load.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok($"Statusul mărfii a fost schimbat în {newStatus}.");
    }

    // DELETE api/loads/{id} — ștergere marfă (doar proprietarul)
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteLoad(Guid id)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdString, out Guid userId)) return Unauthorized();

        var load = await _context.Loads.FindAsync(id);
        if (load == null) return NotFound("Marfa nu a fost găsită.");
        if (load.CreatedById != userId) return Forbid();

        _context.Loads.Remove(load);
        await _context.SaveChangesAsync();
        return Ok("Marfa a fost ștearsă.");
    }
}