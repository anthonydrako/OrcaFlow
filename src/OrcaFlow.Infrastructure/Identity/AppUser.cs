using Microsoft.AspNetCore.Identity;
using OrcaFlow.Domain.Enums;

namespace OrcaFlow.Infrastructure.Identity;

public class AppUser : IdentityUser
{
    public string FullName { get; set; } = default!;
    public UserRole Role { get; set; } = UserRole.Seller;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
