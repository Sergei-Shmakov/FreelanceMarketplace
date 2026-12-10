using FreelancePlatform.Domain.Entities;
using FreelancePlatform.Domain.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace FreelancePlatform.Infrastructure.EntityFramework.Repositories;

public sealed class EFUserRepository(ApplicationDbContext context) : IUserRepository
{
    public async Task<User?> GetByIdAsync(int id)
    {
        return await context.Users
            .Include("_skills")
            .Include("_portfolio")
            .Include("_reviews")
            .Include("_reviews.Contract")
            .Include("_reviews.Reviewer")
            .FirstOrDefaultAsync(user => user.Id == id);
    }

    public async Task AddAsync(User user)
    {
        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(User user)
    {
        EnsureTracked(user);

        // Загруженный агрегат уже отслеживается EF Core.
        // SaveChanges сохраняет изменения, не помечая весь связанный граф Modified.
        await context.SaveChangesAsync();
    }

    private void EnsureTracked(User user)
    {
        if (context.Entry(user).State == EntityState.Detached)
        {
            throw new InvalidOperationException(
                "Нельзя обновить пользователя, который не отслеживается текущим DbContext. " +
                "Сначала получите пользователя через GetByIdAsync этого репозитория, " +
                "измените его и вызовите UpdateAsync.");
        }
    }
}
