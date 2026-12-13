using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Exceptions;
using FreelancePlatform.ValueObjects.Objects;

namespace FreelancePlatform.ValueObjects.Validators;

public sealed class UserNameValidator : IValidator<string>
{
    public const int MAX_LENGTH = 100;

    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new EmptyValueException(nameof(UserName));

        if (value.Length > MAX_LENGTH)
            throw new ValueTooLongException(nameof(UserName), MAX_LENGTH);
    }
}
