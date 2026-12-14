using FreelancePlatform.Application.DTOs.Users;

namespace FreelancePlatform.Application.Interfaces;

public interface IUserService
{
    Task<UserDto> CreateAsync(CreateUserDto dto, CancellationToken cancellationToken);
    Task<UserDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<UserCredentialsDto?> GetCredentialsByEmailAsync(string email, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<UserDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<SkillDto> AddSkillAsync(AddSkillDto dto, CancellationToken cancellationToken);
    Task<PortfolioItemDto> AddPortfolioItemAsync(
        AddPortfolioItemDto dto,
        CancellationToken cancellationToken);
}
