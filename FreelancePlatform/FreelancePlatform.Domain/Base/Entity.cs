namespace FreelancePlatform.Domain.Base;

/// <summary>
/// Базовая сущность доменной модели с идентификатором Guid.
/// </summary>
public abstract class Entity<TId>
    where TId : struct, IEquatable<TId>
{
    public TId Id { get; private set; }

    protected Entity()
    {
        Id = typeof(TId) == typeof(Guid)
            ? (TId)(object)Guid.NewGuid()
            : default;
    }

    protected Entity(TId id)
    {
        if (EqualityComparer<TId>.Default.Equals(id, default))
            throw new ArgumentException("Идентификатор сущности не может быть пустым.", nameof(id));

        Id = id;
    }
}
