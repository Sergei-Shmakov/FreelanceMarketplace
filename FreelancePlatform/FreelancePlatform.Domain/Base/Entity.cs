namespace FreelancePlatform.Domain.Base;

/// <summary>
/// Базовая сущность доменной модели.
/// </summary>
public abstract class Entity<TId>
{
    public TId Id { get; protected set; } = default!;

    // Используется ORM при материализации сущностей из базы данных.
    protected Entity()
    {
    }

    protected Entity(TId id)
    {
        Id = id;
    }
}
