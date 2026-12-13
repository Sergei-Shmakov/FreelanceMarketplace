namespace FreelancePlatform.ValueObjects.Base;

/// <summary>
/// Базовый тип неизменяемого объекта-значения.
/// Два объекта одного конкретного типа равны, если совпадают их значения.
/// </summary>
public abstract class ValueObject<T> : IEquatable<ValueObject<T>>
{
    public T Value { get; }

    protected ValueObject(T value)
    {
        Value = value;
    }

    public bool Equals(ValueObject<T>? other)
    {
        return other is not null
            && GetType() == other.GetType()
            && EqualityComparer<T>.Default.Equals(Value, other.Value);
    }

    public override bool Equals(object? obj)
    {
        return obj is ValueObject<T> other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(GetType(), Value);
    }

    public override string ToString()
        => Value?.ToString() ?? string.Empty;
}
