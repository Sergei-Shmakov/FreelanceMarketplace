using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Validators;

namespace FreelancePlatform.ValueObjects.Objects;

public sealed class Title : ValueObject<string>
{
    public Title(string value) : base(Validate(value))
    {
    }

    private static string Validate(string value)
    {
        Guard.AgainstEmpty(value, nameof(Title));
        return value.Trim();
    }
}
