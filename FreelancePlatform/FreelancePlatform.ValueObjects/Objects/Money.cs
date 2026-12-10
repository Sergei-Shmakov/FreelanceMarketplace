using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Validators;

namespace FreelancePlatform.ValueObjects.Objects;

public sealed class Money : ValueObject<decimal>
{
    public Money(decimal value) : base(value)
    {
        Guard.AgainstInvalidMoney(value);
    }
}
