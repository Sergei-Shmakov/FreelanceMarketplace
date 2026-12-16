using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Exceptions;
using FreelancePlatform.ValueObjects.Objects;

namespace FreelancePlatform.ValueObjects.Validators;

public sealed class ImageUrlValidator : IValidator<string>
{
    public const int MAX_LENGTH = 2048;

    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new EmptyValueException(nameof(ImageUrl));

        if (value.Length > MAX_LENGTH)
            throw new ValueTooLongException(nameof(ImageUrl), MAX_LENGTH);

        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp &&
             uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidUrlException();
        }
    }
}
