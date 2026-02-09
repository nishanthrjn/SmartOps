namespace SmartOps.Services.Identity.Core.Entities;

public class Tenant
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Plan { get; set; } = "Free"; 
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}