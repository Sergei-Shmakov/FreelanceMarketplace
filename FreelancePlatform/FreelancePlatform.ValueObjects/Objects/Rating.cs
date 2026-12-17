using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Validators;

namespace FreelancePlatform.ValueObjects.Objects;

/// <summary>
/// Оценка отзыва в диапазоне от 1 до 5.
/// </summary>
public sealed class Rating : ValueObject<int>
{
    public Rating(int value)
        : base(new RatingValidator(), value)
    {
    }

    public static implicit operator int(Rating rating) => rating.Value;
}
