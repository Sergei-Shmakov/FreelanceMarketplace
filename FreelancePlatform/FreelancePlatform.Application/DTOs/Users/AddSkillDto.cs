namespace FreelancePlatform.Application.DTOs.Users;

public sealed class AddSkillDto
{
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
}
