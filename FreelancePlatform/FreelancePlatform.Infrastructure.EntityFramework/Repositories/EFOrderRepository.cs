using FreelancePlatform.Domain.Entities;
using FreelancePlatform.Domain.Repositories.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace FreelancePlatform.Infrastructure.EntityFramework.Repositories;

public sealed class EFOrderRepository(ApplicationDbContext context)
    : EFRepository<Order, int>(context), IOrderRepository
{
    private DbSet<Order> Orders => Context.Set<Order>();

    public override Task<Order?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        return Orders
            .Include(order => order.Client)
            .Include("_proposals.Freelancer")
            .FirstOrDefaultAsync(order => order.Id == id, cancellationToken);
    }

    public override async Task<IEnumerable<Order>> GetAllAsync(
        CancellationToken cancellationToken,
        bool asNoTracking = false)
    {
        IQueryable<Order> query = Orders
            .Include(order => order.Client)
            .Include("_proposals.Freelancer");

        if (asNoTracking)
            query = query.AsNoTracking();

        return await query.ToListAsync(cancellationToken);
    }

    public override async Task<Order?> AddAsync(
        Order order,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);

        AttachExistingUser(order.Client);

        foreach (var proposal in order.Proposals)
            AttachExistingUser(proposal.Freelancer);

        return await base.AddAsync(order, cancellationToken);
    }

    public override async Task<bool> UpdateAsync(
        Order order,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);

        if (Context.Entry(order).State == EntityState.Detached)
        {
            throw new InvalidOperationException(
                "Нельзя обновить заказ, который не отслеживается текущим DbContext. " +
                "Сначала получите заказ через GetByIdAsync этого репозитория, " +
                "измените его и вызовите UpdateAsync.");
        }

        return await Context.SaveChangesAsync(cancellationToken) > 0;
    }

    private void AttachExistingUser(User user)
    {
        var trackedUser = Context.Set<User>().Local
            .FirstOrDefault(existingUser => existingUser.Id == user.Id);

        if (trackedUser is null)
        {
            Context.Set<User>().Attach(user);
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
