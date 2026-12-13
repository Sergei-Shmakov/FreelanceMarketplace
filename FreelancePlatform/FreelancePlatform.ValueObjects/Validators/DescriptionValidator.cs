using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Exceptions;
namespace FreelancePlatform.ValueObjects.Validators;
public sealed class DescriptionValidator : IValidator<string>
{
    public const int MAX_LENGTH = 4000;
    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new EmptyValueException(nameof(DescriptionValidator));
        if (value.Length > MAX_LENGTH) throw new ValueTooLongException(nameof(DescriptionValidator), MAX_LENGTH);
    }
}