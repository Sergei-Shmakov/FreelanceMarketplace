using FreelancePlatform.Application.DTOs.Reviews;

namespace FreelancePlatform.Application.Interfaces;

public interface IReviewService
{
    Task<ReviewDto> AddAsync(CreateReviewDto dto, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<ReviewDto>> GetForUserAsync(
        int userId,
        CancellationToken cancellationToken);
}
