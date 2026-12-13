using FreelancePlatform.Domain.Base;
using FreelancePlatform.Domain.Repositories.Abstractions.Base;
using Microsoft.EntityFrameworkCore;

namespace FreelancePlatform.Infrastructure.EntityFramework.Repositories;

public class EFRepository<TEntity, TId>(ApplicationDbContext context)
    : IRepository<TEntity, TId>
    where TEntity : Entity<TId>
    where TId : struct, IEquatable<TId>
{
    public virtual async Task<IEnumerable<TEntity>> GetAllAsync(
        CancellationToken cancellationToken,
        bool asNoTracking = false)
    {
        var query = asNoTracking
            ? context.Set<TEntity>().AsNoTracking()
            : context.Set<TEntity>();

        return await query.ToListAsync(cancellationToken);
    }

    public virtual async Task<TEntity?> GetByIdAsync(
        TId id,
        CancellationToken cancellationToken)
    {
        return await context.Set<TEntity>()
            .FindAsync(new object?[] { id }, cancellationToken);
    }

    public virtual async Task<TEntity?> AddAsync(
        TEntity entity,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);

        await context.Set<TEntity>().AddAsync(entity, cancellationToken);

        return await context.SaveChangesAsync(cancellationToken) > 0
            ? entity
            : null;
    }

    public virtual async Task<bool> UpdateAsync(
        TEntity entity,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);

        context.Set<TEntity>().Update(entity);

        return await context.SaveChangesAsync(cancellationToken) > 0;
    }

    public virtual async Task<bool> DeleteAsync(
        TEntity entity,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);

        context.Set<TEntity>().Remove(entity);

        return await context.SaveChangesAsync(cancellationToken) > 0;
    }

    public virtual async Task<bool> DeleteAsync(
        TId id,
        CancellationToken cancellationToken)
    {
        var entity = await GetByIdAsync(id, cancellationToken);

        return entity is not null
            && await DeleteAsync(entity, cancellationToken);
    }
}
