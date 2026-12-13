using FreelancePlatform.ValueObjects.Exceptions;
namespace FreelancePlatform.ValueObjects.Base;
/// <summary>Базовый класс объекта-значения с проверкой и сравнением по значению.</summary>
public abstract class ValueObject<T> : IEquatable<ValueObject<T>>
{
    public T Value { get; }
    protected ValueObject(IValidator<T> validator, T value)
    {
        if (validator is null) throw new ValidatorNullException(nameof(validator));
        validator.Validate(value);
        Value = value;
    }
    public override string ToString() => Value?.ToString() ?? GetType().ToString();
    public override int GetHashCode() => HashCode.Combine(GetType(), Value);
    public override bool Equals(object? other) => Equals(other as ValueObject<T>);
    public bool Equals(ValueObject<T>? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        if (GetType() != other.GetType()) return false;
        return EqualityComparer<T>.Default.Equals(Value, other.Value);
    }
    public static bool operator ==(ValueObject<T>? left, ValueObject<T>? right) => object.Equals(left, right);
    public static bool operator !=(ValueObject<T>? left, ValueObject<T>? right) => !(left == right);
}