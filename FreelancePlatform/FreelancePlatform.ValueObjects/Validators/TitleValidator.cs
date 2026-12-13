using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Exceptions;
using FreelancePlatform.ValueObjects.Objects;

namespace FreelancePlatform.ValueObjects.Validators;

public sealed class TitleValidator : IValidator<string>
{
    public const int MAX_LENGTH = 200;

    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new EmptyValueException(nameof(Title));

        if (value.Length > MAX_LENGTH)
            throw new ValueTooLongException(nameof(Title), MAX_LENGTH);
    }
}
