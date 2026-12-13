namespace FreelancePlatform.ValueObjects.Exceptions;
public class ValueTooLongException : ValidationException
{
    public ValueTooLongException(string fieldName, int maxLength)
        : base($"Значение поля '{fieldName}' не должно превышать {maxLength} символов.") { }
}