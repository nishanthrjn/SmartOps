using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartOps.Services.Identity.Core.Entities;
using SmartOps.Services.Identity.Infrastructure;

namespace SmartOps.Services.Identity.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TenantsController : ControllerBase
{
    private readonly IdentityDbContext _context;

    // This "Constructor" injects the Database connection into the controller
    public TenantsController(IdentityDbContext context)
    {
        _context = context;
    }

    // GET: api/tenants
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Tenant>>> GetTenants()
    {
        return await _context.Tenants.ToListAsync();
    }

    // POST: api/tenants
    [HttpPost]
    public async Task<ActionResult<Tenant>> CreateTenant(Tenant tenant)
    {
        var exists = await _context.Tenants.AnyAsync(t => t.Name == tenant.Name);
        if (exists)
        {
            return Conflict($"A tenant with the name '{tenant.Name}' already exists.");
        }
        // We set these on the server to ensure they are correct
        tenant.Id = Guid.NewGuid();
        tenant.CreatedAt = DateTime.UtcNow;
        
        _context.Tenants.Add(tenant);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTenants), new { id = tenant.Id }, tenant);
    }
}