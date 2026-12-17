using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Exceptions;

namespace FreelancePlatform.ValueObjects.Validators;

public sealed class MoneyValidator : IValidator<decimal>
{
    public const decimal MAX_VALUE = 9999999999999999.99m;
    public const int DECIMAL_PLACES = 2;

    public void Validate(decimal value)
    {
        if (value <= 0)
            throw new InvalidMoneyException();

        if (value > MAX_VALUE)
        {
            throw new InvalidMoneyException(
                $"Сумма не должна превышать {MAX_VALUE:N2}.");
        }

        if (decimal.Round(value, DECIMAL_PLACES) != value)
        {
            throw new InvalidMoneyException(
                $"Сумма должна содержать не более {DECIMAL_PLACES} знаков после запятой.");
        }
    }
}
