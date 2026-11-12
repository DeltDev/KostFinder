using Microsoft.AspNetCore.Identity;

namespace KostFinder.Infrastructure.Models;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}