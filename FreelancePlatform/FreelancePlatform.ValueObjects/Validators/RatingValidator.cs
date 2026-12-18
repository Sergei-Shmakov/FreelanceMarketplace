using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Exceptions;

namespace FreelancePlatform.ValueObjects.Validators;

public sealed class RatingValidator : IValidator<int>
{
    public const int MIN_VALUE = 1;
    public const int MAX_VALUE = 5;

    public void Validate(int value)
    {
        if (value is < MIN_VALUE or > MAX_VALUE)
        {
            throw new InvalidRatingValueException(value);
        }
    }
}
