using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Validators;

namespace FreelancePlatform.ValueObjects.Objects;

public sealed class Description : ValueObject<string>
{
    public Description(string value) : base(Validate(value))
    {
    }

    private static string Validate(string value)
    {
        Guard.AgainstEmpty(value, nameof(Description));
        return value.Trim();
    }
}
