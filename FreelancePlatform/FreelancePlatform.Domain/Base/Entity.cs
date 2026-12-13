namespace FreelancePlatform.Domain.Base;

/// <summary>
/// Базовая сущность доменной модели.
/// </summary>
public abstract class Entity<TId>(TId id)
    where TId : struct, IEquatable<TId>
{
    public TId Id { get; } = id;

    /// <summary>
    /// Защищённый конструктор для Entity Framework.
    /// </summary>
    protected Entity() : this(default!)
    {
    }
}
