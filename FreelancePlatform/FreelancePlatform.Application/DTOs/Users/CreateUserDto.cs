using FreelancePlatform.Domain.Enums;

namespace FreelancePlatform.Application.DTOs.Users;

public sealed class CreateUserDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
}
