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
        int id,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(id, cancellationToken);
        return user is null ? null : mapper.Map<UserDto>(user);
    }

    public async Task<IReadOnlyCollection<UserDto>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var users = await userRepository.GetAllAsync(cancellationToken, asNoTracking: true);
        return mapper.Map<IReadOnlyCollection<UserDto>>(users);
    }
}
