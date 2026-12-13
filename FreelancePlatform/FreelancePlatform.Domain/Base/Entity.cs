namespace FreelancePlatform.Domain.Base;
/// <summary>Базовая сущность доменной модели.</summary>
public abstract class Entity<TId> where TId : struct, IEquatable<TId>
{
    public TId Id { get; }
    /// <summary>Конструктор для материализации сущностей ORM.</summary>
    protected Entity() : this(default) { }
    protected Entity(TId id) { Id = id; }
}