namespace FreelancePlatform.Domain.Repositories.Abstractions;

public interface IIdGenerator
{
    Task<int> NextIdAsync(CancellationToken cancellationToken);
}
