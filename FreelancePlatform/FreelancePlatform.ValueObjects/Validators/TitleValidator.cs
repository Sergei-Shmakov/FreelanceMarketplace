using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Exceptions;
namespace FreelancePlatform.ValueObjects.Validators;
public sealed class TitleValidator : IValidator<string>
{
    public const int MAX_LENGTH = 200;
    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new EmptyValueException(nameof(TitleValidator));
        if (value.Length > MAX_LENGTH) throw new ValueTooLongException(nameof(TitleValidator), MAX_LENGTH);
    }
}