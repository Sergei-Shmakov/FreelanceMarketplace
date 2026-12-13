using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Exceptions;
namespace FreelancePlatform.ValueObjects.Validators;
public sealed class ImageUrlValidator : IValidator<string>
{
    public const int MAX_LENGTH = 2048;
    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new EmptyValueException(nameof(ImageUrlValidator));
        if (value.Length > MAX_LENGTH) throw new ValueTooLongException(nameof(ImageUrlValidator), MAX_LENGTH);
        if (!Uri.IsWellFormedUriString(value, UriKind.Absolute)) throw new InvalidUrlException();
    }
}