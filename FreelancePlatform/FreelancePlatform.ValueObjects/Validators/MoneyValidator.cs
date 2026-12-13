using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Exceptions;
namespace FreelancePlatform.ValueObjects.Validators;
public sealed class MoneyValidator : IValidator<decimal>
{
    public void Validate(decimal value)
    {
        if (value <= 0) throw new InvalidMoneyException();
    }
}