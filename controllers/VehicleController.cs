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
public class VehiclesController : ControllerBase
{
    private readonly AppDbContext _context;

    public VehiclesController(AppDbContext context) { _context = context; }

    [HttpPost]
    public async Task<IActionResult> CreateVehicle(CreateVehicleDto dto)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdString, out Guid userId)) return Unauthorized();

        var vehicle = new Vehicle {
            LicensePlate = dto.LicensePlate, Type = dto.Type,
            CapacityWeight = dto.CapacityWeight, CapacityVolume = dto.CapacityVolume,
            OwnerId = userId
        };
        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();
        return Ok("Camionul a fost adăugat cu succes!");
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAllVehicles()
    {
        var vehicles = await _context.Vehicles.Include(v => v.Owner).OrderByDescending(v => v.CreatedAt)
            .Select(v => new VehicleResponseDto {
                Id = v.Id, LicensePlate = v.LicensePlate, Type = v.Type,
                CapacityWeight = v.CapacityWeight, CapacityVolume = v.CapacityVolume,
                Status = v.AvailabilityStatus.ToString(), CreatedAt = v.CreatedAt,
                OwnerEmail = v.Owner != null ? v.Owner.Email : "Necunoscut"
            }).ToListAsync();
        return Ok(vehicles);
    }

    [HttpGet("my-vehicles")]
    public async Task<IActionResult> GetMyVehicles()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdString, out Guid userId)) return Unauthorized();

        var vehicles = await _context.Vehicles.Include(v => v.Owner)
            .Where(v => v.OwnerId == userId)
            .OrderByDescending(v => v.CreatedAt)
            .Select(v => new VehicleResponseDto {
                Id = v.Id, LicensePlate = v.LicensePlate, Type = v.Type,
                CapacityWeight = v.CapacityWeight, CapacityVolume = v.CapacityVolume,
                Status = v.AvailabilityStatus.ToString(), CreatedAt = v.CreatedAt,
                OwnerEmail = v.Owner != null ? v.Owner.Email : "Necunoscut"
            }).ToListAsync();
        return Ok(vehicles);
    }

    // PATCH api/vehicles/{id}/status — schimbare status camion (doar proprietarul)
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateVehicleStatus(Guid id, UpdateVehicleStatusDto dto)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdString, out Guid userId)) return Unauthorized();

        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle == null) return NotFound("Camionul nu a fost găsit.");
        if (vehicle.OwnerId != userId) return Forbid();

        if (!Enum.TryParse<VehicleStatus>(dto.Status, true, out var newStatus))
            return BadRequest("Status invalid. Valori acceptate: AVAILABLE, BUSY, OFFLINE");

        vehicle.AvailabilityStatus = newStatus;
        await _context.SaveChangesAsync();
        return Ok($"Statusul camionului a fost schimbat în {newStatus}.");
    }

    // DELETE api/vehicles/{id} — ștergere camion (doar proprietarul)
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteVehicle(Guid id)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdString, out Guid userId)) return Unauthorized();

        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle == null) return NotFound("Camionul nu a fost găsit.");
        if (vehicle.OwnerId != userId) return Forbid();

        _context.Vehicles.Remove(vehicle);
        await _context.SaveChangesAsync();
        return Ok("Camionul a fost șters.");
    }
}