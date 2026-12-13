namespace FreelancePlatform.Domain.Exceptions;

/// <summary>
/// Исключение, возникающее, если обязательный аргумент имеет значение null.
/// </summary>
public class ArgumentNullValueException(string paramName)
    : ArgumentNullException(
        paramName,
        $"Значение аргумента '{paramName}' не может быть null.");
