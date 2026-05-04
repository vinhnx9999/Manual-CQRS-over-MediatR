
using Microsoft.AspNetCore.Identity;

namespace TMS.Domain.Entities;

public sealed class UserEntity : IdentityUser
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string? RefreshToken { get; set; }
    public DateTimeOffset? RefreshTokenExpiryTime { get; set; }
}
