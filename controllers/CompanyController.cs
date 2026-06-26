using backend.Data;
using Backend.DTOs;
using backend.models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CompanyController : ControllerBase
{
    private readonly AppDbContext _context;

    public CompanyController(AppDbContext context) { _context = context; }

    [HttpPost]
    public async Task<IActionResult> CreateCompany(CreateCompanyDto dto)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdString, out Guid userId)) return Unauthorized();

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null) return NotFound("User-ul nu a fost găsit.");
        if (user.CompanyId != null) return BadRequest("Acest utilizator are deja o companie asociată.");

        var company = new Company
        {
            Name = dto.Name, VatNumber = dto.VatNumber, Address = dto.Address,
            Country = dto.Country, City = dto.City, Phone = dto.Phone, Email = dto.Email
        };

        _context.Companies.Add(company);
        user.CompanyId = company.Id;
        await _context.SaveChangesAsync();

        return Ok("Compania a fost creată cu succes și asociată utilizatorului.");
    }

    [HttpGet("my-company")]
    public async Task<IActionResult> GetMyCompany()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdString, out Guid userId)) return Unauthorized();

        var user = await _context.Users.Include(u => u.Company).FirstOrDefaultAsync(u => u.Id == userId);
        if (user?.Company == null) return NotFound("Nu ai nicio companie asociată.");

        return Ok(MapToDto(user.Company));
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetCompanyById(Guid id)
    {
        var company = await _context.Companies.FindAsync(id);
        if (company == null) return NotFound("Compania nu a fost găsită.");
        return Ok(MapToDto(company));
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchCompanies([FromQuery] string query)
    {
        if (string.IsNullOrWhiteSpace(query)) return Ok(new List<CompanyResponseDto>());

        var q = query.ToLower();
        var companies = await _context.Companies
            .Where(c => c.Name.ToLower().Contains(q) ||
                        c.VatNumber.ToLower().Contains(q) ||
                        c.City.ToLower().Contains(q) ||
                        c.Country.ToLower().Contains(q))
            .ToListAsync();

        return Ok(companies.Select(MapToDto).ToList());
    }

    [HttpPost("{id}/rate")]
    public async Task<IActionResult> RateCompany(Guid id, RateCompanyDto dto)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdString, out Guid userId)) return Unauthorized();

        if (dto.Rating < 1 || dto.Rating > 5)
            return BadRequest("Rating-ul trebuie să fie între 1 și 5.");

        var company = await _context.Companies.FindAsync(id);
        if (company == null) return NotFound("Compania nu a fost găsită.");

        var currentUser = await _context.Users.FindAsync(userId);
        if (currentUser?.CompanyId == id)
            return BadRequest("Nu poți acorda rating propriei companii.");

        var existing = await _context.CompanyRatings
            .FirstOrDefaultAsync(r => r.CompanyId == id && r.GivenByUserId == userId);

        if (existing != null)
        {
            existing.Score = dto.Rating;
            existing.CreatedAt = DateTime.UtcNow;
        }
        else
        {
            _context.CompanyRatings.Add(new CompanyRating
            {
                CompanyId = id,
                GivenByUserId = userId,
                Score = dto.Rating
            });
        }

        await _context.SaveChangesAsync();

        var allScores = await _context.CompanyRatings
            .Where(r => r.CompanyId == id)
            .Select(r => r.Score)
            .ToListAsync();

        company.Rating = (float)Math.Round(allScores.Average(), 1);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Rating acordat cu succes!", newRating = company.Rating });
    }

    [HttpGet("{id}/ratings")]
    public async Task<IActionResult> GetRatings(Guid id)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdString, out Guid userId)) return Unauthorized();

        var user = await _context.Users.FindAsync(userId);
        if (user?.CompanyId != id) return Forbid();

        var ratings = await _context.CompanyRatings
            .Include(r => r.GivenByUser)
                .ThenInclude(u => u!.Company)
            .Where(r => r.CompanyId == id)
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new {
                Score = r.Score,
                GivenByEmail = r.GivenByUser!.Email,
                GivenByCompany = r.GivenByUser.Company != null ? r.GivenByUser.Company.Name : "Fără companie",
                Date = r.CreatedAt
            })
            .ToListAsync();

        return Ok(ratings);
    }

    private static CompanyResponseDto MapToDto(Company c) => new()
    {
        Id = c.Id, Name = c.Name, VatNumber = c.VatNumber,
        Address = c.Address, Country = c.Country, City = c.City,
        Rating = c.Rating, CreatedAt = c.CreatedAt
    };
}