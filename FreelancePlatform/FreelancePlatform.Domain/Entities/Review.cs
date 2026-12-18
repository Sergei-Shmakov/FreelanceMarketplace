using FreelancePlatform.Domain.Base;
using FreelancePlatform.Domain.Enums;
using FreelancePlatform.Domain.Exceptions;
using FreelancePlatform.ValueObjects.Objects;

namespace FreelancePlatform.Domain.Entities;

public class Review : Entity<Guid>
{
    public Contract Contract { get; private set; }
    public User Reviewer { get; private set; }
    public User TargetUser { get; private set; }
    public Rating Rating { get; private set; }
    public ReviewComment Comment { get; private set; }

    private Review() : base()
    {
        Contract = null!;
        Reviewer = null!;
        TargetUser = null!;
        Rating = null!;
        Comment = null!;
    }

    public Review(
        Contract contract,
        User reviewer,
        User targetUser,
        Rating rating,
        ReviewComment comment)
    {
        Contract = contract ?? throw new ArgumentNullValueException(nameof(contract));
        Reviewer = reviewer ?? throw new ArgumentNullValueException(nameof(reviewer));
        TargetUser = targetUser ?? throw new ArgumentNullValueException(nameof(targetUser));
        Rating = rating ?? throw new ArgumentNullValueException(nameof(rating));
        Comment = comment ?? throw new ArgumentNullValueException(nameof(comment));

        if (contract.Status != ContractStatus.Completed)
            throw new InvalidReviewException(
                "Оставить отзыв можно только после завершения контракта.",
                contract.Id,
                reviewer.Id,
                targetUser.Id);

        var clientReviewsFreelancer = reviewer.Id == contract.Client.Id &&
                                      targetUser.Id == contract.Freelancer.Id;
        var freelancerReviewsClient = reviewer.Id == contract.Freelancer.Id &&
                                      targetUser.Id == contract.Client.Id;

        if (reviewer.Id == targetUser.Id || (!clientReviewsFreelancer && !freelancerReviewsClient))
            throw new InvalidReviewException(
                "Отзыв могут оставить только участники контракта друг о друге.",
                contract.Id,
                reviewer.Id,
                targetUser.Id);
    }
}
