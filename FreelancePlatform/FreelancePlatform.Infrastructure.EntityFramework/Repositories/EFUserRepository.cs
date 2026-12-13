using FreelancePlatform.Domain.Entities;
using FreelancePlatform.Domain.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace FreelancePlatform.Infrastructure.EntityFramework.Repositories;

public sealed class EFUserRepository(ApplicationDbContext context)
    : EFRepository<User, int>(context), IUserRepository
{
    private readonly DbSet<User> _users = context.Set<User>();

    public override Task<User?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return _users
            .Include("_skills")
            .Include("_portfolio")
            .Include("_reviews")
            .Include("_reviews.Contract")
            .Include("_reviews.Reviewer")
            .FirstOrDefaultAsync(user => user.Id == id, cancellationToken);
    }

    public override async Task<IEnumerable<User>> GetAllAsync(
        CancellationToken cancellationToken,
        bool asNoTracking = false)
    {
        IQueryable<User> query = _users
            .Include("_skills")
            .Include("_portfolio")
            .Include("_reviews")
            .Include("_reviews.Contract")
            .Include("_reviews.Reviewer");

        if (asNoTracking)
            query = query.AsNoTracking();

        return await query.ToListAsync(cancellationToken);
    }

    public override async Task<bool> UpdateAsync(
        User user,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);

        if (context.Entry(user).State == EntityState.Detached)
        {
            throw new InvalidOperationException(
                "Нельзя обновить пользователя, который не отслеживается текущим DbContext. " +
                "Сначала получите пользователя через GetByIdAsync этого репозитория, " +
                "измените его и вызовите UpdateAsync.");
        }

        return await context.SaveChangesAsync(cancellationToken) > 0;
    }
}
