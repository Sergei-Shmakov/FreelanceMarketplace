using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Exceptions;
using FreelancePlatform.ValueObjects.Objects;

namespace FreelancePlatform.ValueObjects.Validators;

public sealed class PasswordHashValidator : IValidator<string>
{
    public const int MAX_LENGTH = 512;

    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new EmptyValueException(nameof(PasswordHash));

        if (value.Length > MAX_LENGTH)
            throw new ValueTooLongException(nameof(PasswordHash), MAX_LENGTH);
    }
}
