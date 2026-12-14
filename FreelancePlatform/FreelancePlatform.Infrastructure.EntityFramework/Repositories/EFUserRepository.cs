using FreelancePlatform.Domain.Entities;
using FreelancePlatform.Domain.Repositories.Abstractions;
using FreelancePlatform.ValueObjects.Objects;
using Microsoft.EntityFrameworkCore;

namespace FreelancePlatform.Infrastructure.EntityFramework.Repositories;

public sealed class EFUserRepository(ApplicationDbContext context)
    : EFRepository<User, int>(context), IUserRepository
{
    private DbSet<User> Users => Context.Set<User>();

    public Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        var normalizedEmail = new Email(email.Trim().ToLowerInvariant());

        // Email хранится через EF ValueConverter, поэтому сравниваем сам Value Object,
        // а EF Core преобразует правую часть в строковое значение столбца.
        return Users.FirstOrDefaultAsync(
            user => user.Email == normalizedEmail,
            cancellationToken);
    }

    public override Task<User?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return Users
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
        IQueryable<User> query = Users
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

        if (Context.Entry(user).State == EntityState.Detached)
        {
            throw new InvalidOperationException(
                "Нельзя обновить пользователя, который не отслеживается текущим DbContext. " +
                "Сначала получите пользователя через GetByIdAsync этого репозитория, " +
                "измените его и вызовите UpdateAsync.");
        }

        return await Context.SaveChangesAsync(cancellationToken) > 0;
    }
}
