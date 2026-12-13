using FreelancePlatform.Domain.Base;
using FreelancePlatform.Domain.Enums;
using FreelancePlatform.Domain.Exceptions;
using FreelancePlatform.ValueObjects.Objects;

namespace FreelancePlatform.Domain.Entities;

public class Review : Entity<int>
{
    public Contract Contract { get; private set; }
    public User Reviewer { get; private set; }
    public User TargetUser { get; private set; }
    public int Rating { get; private set; }
    public ReviewComment Comment { get; private set; }

    // Используется ORM при загрузке отзыва из базы данных.
    private Review() : base()
    {
        Contract = null!;
        Reviewer = null!;
        TargetUser = null!;
        Comment = null!;
    }

    public Review(
        int id,
        Contract contract,
        User reviewer,
        User targetUser,
        int rating,
        ReviewComment comment) : base(id)
    {
        if (rating is < 1 or > 5)
            throw new InvalidRatingException(rating);

        Contract = contract ?? throw new ArgumentNullValueException(nameof(contract));
        Reviewer = reviewer ?? throw new ArgumentNullValueException(nameof(reviewer));
        TargetUser = targetUser ?? throw new ArgumentNullValueException(nameof(targetUser));
        Comment = comment ?? throw new ArgumentNullValueException(nameof(comment));

        if (contract.Status != ContractStatus.Completed)
        {
            throw new InvalidReviewException(
                "Оставить отзыв можно только после завершения контракта.");
        }

        var clientReviewsFreelancer =
            reviewer.Id == contract.Client.Id &&
            targetUser.Id == contract.Freelancer.Id;

        var freelancerReviewsClient =
            reviewer.Id == contract.Freelancer.Id &&
            targetUser.Id == contract.Client.Id;

        if (reviewer.Id == targetUser.Id ||
            (!clientReviewsFreelancer && !freelancerReviewsClient))
        {
            throw new InvalidReviewException(
                "Отзыв могут оставить только участники контракта друг о друге.");
        }

        Rating = rating;
    }
}
