using FreelancePlatform.Application.DTOs.Reviews;
using FreelancePlatform.Domain.Enums;

namespace FreelancePlatform.Application.DTOs.Users;

public sealed class UserDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public decimal Rating { get; set; }
    public IReadOnlyCollection<SkillDto> Skills { get; set; } = Array.Empty<SkillDto>();
    public IReadOnlyCollection<PortfolioItemDto> Portfolio { get; set; } = Array.Empty<PortfolioItemDto>();
    public IReadOnlyCollection<ReviewDto> Reviews { get; set; } = Array.Empty<ReviewDto>();
}

public sealed class SkillDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public sealed class PortfolioItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
}
