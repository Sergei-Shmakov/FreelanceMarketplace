using AutoMapper;
using FreelancePlatform.Application.DTOs.Reviews;
using FreelancePlatform.Application.Interfaces;
using FreelancePlatform.Domain.Entities;
using FreelancePlatform.Domain.Exceptions;
using FreelancePlatform.Domain.Repositories.Abstractions;

namespace FreelancePlatform.Application.Services;

public sealed class ReviewService(
    IContractRepository contractRepository,
    IUserRepository userRepository,
    IMapper mapper) : IReviewService
{
    public async Task<ReviewDto> AddAsync(
        CreateReviewDto dto,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (dto.ContractId == Guid.Empty)
            throw new InvalidReviewException("Не указан корректный ID контракта.");

        if (dto.ReviewerId == Guid.Empty)
            throw new InvalidReviewException("Не удалось определить автора отзыва из токена.");

        if (dto.TargetUserId == Guid.Empty)
            throw new InvalidReviewException("Не указан получатель отзыва.");

        var contract = await contractRepository.GetByIdAsync(dto.ContractId, cancellationToken)
            ?? throw new KeyNotFoundException($"Контракт с ID={dto.ContractId} не найден.");

        if (contract.Status != FreelancePlatform.Domain.Enums.ContractStatus.Completed)
            throw new InvalidReviewException(
                "Оставить отзыв можно только после завершения контракта.",
                contract.Id,
                dto.ReviewerId,
                dto.TargetUserId);

        User reviewer;
        User targetUser;

        if (contract.Client.Id == dto.ReviewerId &&
            contract.Freelancer.Id == dto.TargetUserId)
        {
            reviewer = contract.Client;
            targetUser = contract.Freelancer;
        }
        else if (contract.Freelancer.Id == dto.ReviewerId &&
                 contract.Client.Id == dto.TargetUserId)
        {
            reviewer = contract.Freelancer;
            targetUser = contract.Client;
        }
        else
        {
            throw new InvalidReviewException(
                "Отзыв могут оставить только участники контракта друг о друге.",
                contract.Id,
                dto.ReviewerId,
                dto.TargetUserId);
        }

        // Загружаем коллекцию отзывов целевого пользователя, чтобы доменная
        // проверка повторного отзыва работала до обращения к уникальному индексу БД.
        targetUser = await userRepository.GetByIdAsync(targetUser.Id, cancellationToken)
            ?? throw new KeyNotFoundException(
                $"Пользователь с ID={targetUser.Id} не найден.");

        var review = mapper.Map<Review>(dto, options =>
        {
            options.Items["Contract"] = contract;
            options.Items["Reviewer"] = reviewer;
            options.Items["TargetUser"] = targetUser;
        });

        targetUser.AddReview(review);

        if (!await userRepository.UpdateAsync(targetUser, cancellationToken))
            throw new InvalidOperationException("Не удалось сохранить отзыв.");

        return mapper.Map<ReviewDto>(review);
    }

    public async Task<IReadOnlyCollection<ReviewDto>> GetForUserAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new KeyNotFoundException($"Пользователь с ID={userId} не найден.");

        return mapper.Map<IReadOnlyCollection<ReviewDto>>(user.Reviews);
    }
}
