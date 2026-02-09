using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartOps.Services.Identity.Core.Entities;
using SmartOps.Services.Identity.Infrastructure;

namespace SmartOps.Services.Identity.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IdentityDbContext _context;

    public UsersController(IdentityDbContext context)
    {
        _context = context;
    }

    // GET: api/users/tenant/uuid-here
    [HttpGet("tenant/{tenantId}")]
    public async Task<ActionResult<IEnumerable<User>>> GetUsersByTenant(Guid tenantId)
    {
        return await _context.Users
            .Where(u => u.TenantId == tenantId)
            .ToListAsync();
    }

    // POST: api/users
    [HttpPost]
    public async Task<ActionResult<User>> CreateUser(User user)
    {
        // 1. Verify the tenant actually exists before adding a user to it
        var tenantExists = await _context.Tenants.AnyAsync(t => t.Id == user.TenantId);
        if (!tenantExists)
        {
            return BadRequest("The specified Tenant does not exist.");
        }

        user.Id = Guid.NewGuid();
        user.CreatedAt = DateTime.UtcNow;

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Ok(user);
    }
}