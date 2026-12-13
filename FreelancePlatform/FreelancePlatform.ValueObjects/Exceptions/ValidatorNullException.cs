namespace FreelancePlatform.ValueObjects.Exceptions;
public class ValidatorNullException : ValidationException
{
    public ValidatorNullException(string parameterName)
        : base($"Валидатор '{parameterName}' не может быть null.") { }
}