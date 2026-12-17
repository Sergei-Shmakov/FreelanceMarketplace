namespace FreelancePlatform.ValueObjects.Exceptions;

public sealed class InvalidRatingValueException : ValidationException
{
    public InvalidRatingValueException(int value)
        : base($"Недопустимая оценка: {value}. Допустимое значение — целое число от 1 до 5.")
    {
        Value = value;
    }

    public int Value { get; }
}
