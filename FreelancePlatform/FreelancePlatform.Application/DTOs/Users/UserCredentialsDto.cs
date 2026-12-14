using FreelancePlatform.Domain.Enums;

namespace FreelancePlatform.Application.DTOs.Users;

public sealed class UserCredentialsDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
}
