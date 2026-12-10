using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Validators;

namespace FreelancePlatform.ValueObjects.Objects;

public sealed class PasswordHash : ValueObject<string>
{
    public PasswordHash(string value) : base(Validate(value))
    {
    }

    private static string Validate(string value)
    {
        Guard.AgainstEmpty(value, nameof(PasswordHash));
        return value;
    }
}
