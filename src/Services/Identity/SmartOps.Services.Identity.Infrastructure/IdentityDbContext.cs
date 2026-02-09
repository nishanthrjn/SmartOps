using Microsoft.EntityFrameworkCore;
using SmartOps.Services.Identity.Core.Entities;

namespace SmartOps.Services.Identity.Infrastructure;

public class IdentityDbContext : DbContext
{
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options)
    {
    }

    // These tell the database to create the tables
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<User> Users { get; set; }

    // This method MUST be inside the IdentityDbContext class
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // This makes sure no two users can have the same email
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // This makes sure no two tenants can have the exact same name
        modelBuilder.Entity<Tenant>()
            .HasIndex(t => t.Name)
            .IsUnique();
    }
}