using FreelancePlatform.ValueObjects.Exceptions;

namespace FreelancePlatform.ValueObjects.Base;

/// <summary>
/// Базовый класс объекта-значения.
/// Равенство определяется типом конкретного Value Object и его значением.
/// </summary>
public abstract class ValueObject<T> : IEquatable<ValueObject<T>>
{
    public T Value { get; }

    protected ValueObject(IValidator<T> validator, T value)
    {
        if (validator is null)
            throw new ValidatorNullException(nameof(validator));

        validator.Validate(value);
        Value = value;
    }

    public override string ToString()
        => Value?.ToString() ?? GetType().ToString();

    public override int GetHashCode()
        => HashCode.Combine(GetType(), EqualityComparer<T>.Default.GetHashCode(Value!));

    public override bool Equals(object? other)
        => Equals(other as ValueObject<T>);

    public bool Equals(ValueObject<T>? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return GetType() == other.GetType()
            && EqualityComparer<T>.Default.Equals(Value, other.Value);
    }

    public static bool operator ==(ValueObject<T>? left, ValueObject<T>? right)
        => object.Equals(left, right);

    public static bool operator !=(ValueObject<T>? left, ValueObject<T>? right)
        => !(left == right);
}
