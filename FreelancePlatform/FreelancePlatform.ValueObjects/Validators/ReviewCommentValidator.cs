using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Exceptions;
namespace FreelancePlatform.ValueObjects.Validators;
public sealed class ReviewCommentValidator : IValidator<string>
{
    public const int MAX_LENGTH = 2000;
    public void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new EmptyValueException(nameof(ReviewCommentValidator));
        if (value.Length > MAX_LENGTH) throw new ValueTooLongException(nameof(ReviewCommentValidator), MAX_LENGTH);
    }
}