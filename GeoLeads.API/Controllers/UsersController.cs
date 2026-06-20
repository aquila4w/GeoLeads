using GeoLeads.API.Dtos;
using GeoLeads.Data.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GeoLeads.API.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<List<UserDto>> GetAll(CancellationToken ct)
        => await db.Users.AsNoTracking()
            .Select(u => new UserDto(u.Id, u.Email, u.FirstName, u.LastName, u.PhoneNumber, u.UserTypeId))
            .ToListAsync(ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDto>> GetById(int id, CancellationToken ct)
    {
        var user = await db.Users.AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new UserDto(u.Id, u.Email, u.FirstName, u.LastName, u.PhoneNumber, u.UserTypeId))
            .FirstOrDefaultAsync(ct);

        return user is null ? NotFound() : user;
    }
}
