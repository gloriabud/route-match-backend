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
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context) { _context = context; }

    // GET api/admin/stats — statistici globale
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var stats = new StatsDto
        {
            TotalUsers = await _context.Users.CountAsync(),
            TotalCompanies = await _context.Companies.CountAsync(),
            TotalLoads = await _context.Loads.CountAsync(),
            TotalVehicles = await _context.Vehicles.CountAsync(),
            TotalMessages = await _context.Messages.CountAsync(),
            ActiveLoads = await _context.Loads.CountAsync(l => l.Status == LoadStatus.OPEN),
            SuspendedUsers = await _context.Users.CountAsync(u => u.Status == UserStatus.Suspended)
        };
        return Ok(stats);
    }

    // GET api/admin/users — toți utilizatorii
    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _context.Users
            .Include(u => u.Company)
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new UserAdminDto
            {
                Id = u.Id,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Phone = u.Phone,
                Role = u.Role.ToString(),
                Status = u.Status.ToString(),
                CompanyName = u.Company != null ? u.Company.Name : null,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();

        return Ok(users);
    }

    // PATCH api/admin/users/{id}/status — suspendă/activează cont
    [HttpPatch("users/{id}/status")]
    public async Task<IActionResult> UpdateUserStatus(Guid id, UpdateUserStatusDto dto)
    {
        // Admin nu se poate suspenda pe sine
        var adminIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (Guid.TryParse(adminIdString, out Guid adminId) && adminId == id)
            return BadRequest("Nu te poți suspenda pe tine însuți.");

        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound("Utilizatorul nu a fost găsit.");

        if (!Enum.TryParse<UserStatus>(dto.Status, true, out var newStatus))
            return BadRequest("Status invalid. Valori acceptate: Active, Suspended");

        user.Status = newStatus;
        user.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return Ok(new { message = $"Statusul utilizatorului a fost schimbat în {newStatus}." });
    }

    // DELETE api/admin/users/{id} — șterge utilizator
    [HttpDelete("users/{id}")]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        var adminIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (Guid.TryParse(adminIdString, out Guid adminId) && adminId == id)
            return BadRequest("Nu te poți șterge pe tine însuți.");

        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound("Utilizatorul nu a fost găsit.");

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return Ok("Utilizatorul a fost șters.");
    }

    // GET api/admin/loads — toate mărfurile
    [HttpGet("loads")]
    public async Task<IActionResult> GetAllLoads()
    {
        var loads = await _context.Loads
            .Include(l => l.CreatedBy)
            .OrderByDescending(l => l.CreatedAt)
            .Select(l => new {
                l.Id, l.Title, l.PickupCity, l.PickupCountry,
                l.DeliveryCity, l.DeliveryCountry,
                l.Price, l.Currency, l.Weight,
                Status = l.Status.ToString(),
                l.CreatedAt,
                ShipperEmail = l.CreatedBy != null ? l.CreatedBy.Email : "Necunoscut"
            })
            .ToListAsync();

        return Ok(loads);
    }

    // DELETE api/admin/loads/{id} — șterge orice marfă
    [HttpDelete("loads/{id}")]
    public async Task<IActionResult> DeleteLoad(Guid id)
    {
        var load = await _context.Loads.FindAsync(id);
        if (load == null) return NotFound("Marfa nu a fost găsită.");

        _context.Loads.Remove(load);
        await _context.SaveChangesAsync();
        return Ok("Marfa a fost ștearsă de admin.");
    }
}