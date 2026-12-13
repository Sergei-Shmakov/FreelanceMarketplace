using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Exceptions;
namespace FreelancePlatform.ValueObjects.Validators;
public sealed class CategoryNameValidator : IValidator<string>
{
    public const int MAX_LENGTH = 100;
    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new EmptyValueException(nameof(CategoryNameValidator));
        if (value.Length > MAX_LENGTH) throw new ValueTooLongException(nameof(CategoryNameValidator), MAX_LENGTH);
    }
}