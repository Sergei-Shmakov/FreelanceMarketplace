using FreelancePlatform.Domain.Entities;
using FreelancePlatform.Domain.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace FreelancePlatform.Infrastructure.EntityFramework.Repositories;

public sealed class EFOrderRepository(ApplicationDbContext context) : IOrderRepository
{
    public async Task<Order?> GetByIdAsync(int id)
    {
        return await context.Orders
            .Include(order => order.Client)
            .Include("_proposals.Freelancer")
            .FirstOrDefaultAsync(order => order.Id == id);
    }

    public async Task AddAsync(Order order)
    {
        AttachExistingUser(order.Client);

        foreach (var proposal in order.Proposals)
            AttachExistingUser(proposal.Freelancer);

        await context.Orders.AddAsync(order);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Order order)
    {
        EnsureTracked(order);

        // Агрегат загружается вместе с заказчиком и откликами.
        // Изменения его свойств и коллекции отслеживаются автоматически.
        await context.SaveChangesAsync();
    }

    private void EnsureTracked(Order order)
    {
        if (context.Entry(order).State == EntityState.Detached)
        {
            throw new InvalidOperationException(
                "Нельзя обновить заказ, который не отслеживается текущим DbContext. " +
                "Сначала получите заказ через GetByIdAsync этого репозитория, " +
                "измените его и вызовите UpdateAsync.");
        }
    }

    private void AttachExistingUser(User user)
    {
        var trackedUser = context.Users.Local
            .FirstOrDefault(existingUser => existingUser.Id == user.Id);

        if (trackedUser is null)
        {
            context.Users.Attach(user);
            return;
        }

        if (!ReferenceEquals(trackedUser, user))
        {
            throw new InvalidOperationException(
                $"Пользователь с Id={user.Id} уже отслеживается другим экземпляром. " +
                "Используйте загруженный из этого DbContext экземпляр пользователя.");
        }
    }
}
