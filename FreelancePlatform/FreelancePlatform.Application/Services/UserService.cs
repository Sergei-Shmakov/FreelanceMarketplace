using AutoMapper;
using FreelancePlatform.Application.DTOs.Users;
using FreelancePlatform.Application.Interfaces;
using FreelancePlatform.Domain.Entities;
using FreelancePlatform.Domain.Repositories.Abstractions;

namespace FreelancePlatform.Application.Services;

public sealed class UserService(
    IUserRepository userRepository,
    IMapper mapper) : IUserService
{
    public async Task<UserDto> CreateAsync(
        CreateUserDto dto,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var user = mapper.Map<User>(dto);
        var createdUser = await userRepository.AddAsync(user, cancellationToken);

        if (createdUser is null)
            throw new InvalidOperationException("Не удалось сохранить пользователя.");

        return mapper.Map<UserDto>(createdUser);
    }

    public async Task<UserDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(id, cancellationToken);
        return user is null ? null : mapper.Map<UserDto>(user);
    }

    public async Task<UserCredentialsDto?> GetCredentialsByEmailAsync(
        string email,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        var user = await userRepository.GetByEmailAsync(email, cancellationToken);

        if (user is null)
            return null;

        return new UserCredentialsDto
        {
            Id = user.Id,
            Email = user.Email.Value,
            PasswordHash = user.PasswordHash.Value,
            Role = user.Role
        };
    }

    public async Task<IReadOnlyCollection<UserDto>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var users = await userRepository.GetAllAsync(cancellationToken, asNoTracking: true);
        return mapper.Map<IReadOnlyCollection<UserDto>>(users);
    }

    public async Task<SkillDto> AddSkillAsync(
        AddSkillDto dto,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var user = await userRepository.GetByIdAsync(dto.UserId, cancellationToken)
            ?? throw new KeyNotFoundException($"Пользователь с ID={dto.UserId} не найден.");

        var skill = mapper.Map<Skill>(dto);
        user.AddSkill(skill);

        if (!await userRepository.UpdateAsync(user, cancellationToken))
            throw new InvalidOperationException("Не удалось сохранить навык пользователя.");

        return mapper.Map<SkillDto>(skill);
    }

    public async Task<PortfolioItemDto> AddPortfolioItemAsync(
        AddPortfolioItemDto dto,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var user = await userRepository.GetByIdAsync(dto.UserId, cancellationToken)
            ?? throw new KeyNotFoundException($"Пользователь с ID={dto.UserId} не найден.");

        var portfolioItem = mapper.Map<PortfolioItem>(dto);
        user.AddPortfolioItem(portfolioItem);

        if (!await userRepository.UpdateAsync(user, cancellationToken))
        {
            throw new InvalidOperationException(
                "Не удалось сохранить элемент портфолио пользователя.");
        }

        return mapper.Map<PortfolioItemDto>(portfolioItem);
    }
}
