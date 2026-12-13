using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Validators;

namespace FreelancePlatform.ValueObjects.Objects;

public sealed class ImageUrl : ValueObject<string>
{
    public ImageUrl(string value) : base(Validate(value))
    {
    }

    private static string Validate(string value)
    {
        Guard.AgainstEmpty(value, nameof(ImageUrl));

        var normalizedValue = value.Trim();
        Guard.AgainstInvalidUrl(normalizedValue);

        return normalizedValue;
    }
}
