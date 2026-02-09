namespace SmartOps.Services.Identity.Core.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    
    // The "Foreign Key" - links this user to a specific Tenant
    public Guid TenantId { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}