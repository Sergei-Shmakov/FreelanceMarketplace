using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Exceptions;
using FreelancePlatform.ValueObjects.Objects;

namespace FreelancePlatform.ValueObjects.Validators;

public sealed class DescriptionValidator : IValidator<string>
{
    public const int MAX_LENGTH = 4000;

    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new EmptyValueException(nameof(Description));

        if (value.Length > MAX_LENGTH)
            throw new ValueTooLongException(nameof(Description), MAX_LENGTH);
    }
}
