using FreelancePlatform.ValueObjects.Base;
using FreelancePlatform.ValueObjects.Validators;

namespace FreelancePlatform.ValueObjects.Objects;

public sealed class ReviewComment : ValueObject<string>
{
    public ReviewComment(string value)
        : base(new ReviewCommentValidator(), value)
    {
    }
}
