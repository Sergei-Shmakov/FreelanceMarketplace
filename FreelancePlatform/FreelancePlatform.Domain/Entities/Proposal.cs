using FreelancePlatform.Domain.Base;
using FreelancePlatform.Domain.Enums;
using FreelancePlatform.Domain.Exceptions;
using FreelancePlatform.ValueObjects.Objects;

namespace FreelancePlatform.Domain.Entities;

public class Proposal : Entity<int>
{
    public Order Order { get; private set; }
    public User Freelancer { get; private set; }
    public Description Message { get; private set; }
    public Money ProposedPrice { get; private set; }
    public ProposalStatus Status { get; private set; }

    // Используется ORM при загрузке отклика из базы данных.
    private Proposal() : base()
    {
        Order = null!;
        Freelancer = null!;
        Message = null!;
        ProposedPrice = null!;
    }

    public Proposal(
        int id,
        Order order,
        User freelancer,
        Description message,
        Money proposedPrice) : base(id)
    {
        Order = order ?? throw new ArgumentNullValueException(nameof(order));
        Freelancer = freelancer ?? throw new ArgumentNullValueException(nameof(freelancer));
        Message = message ?? throw new ArgumentNullValueException(nameof(message));
        ProposedPrice = proposedPrice ?? throw new ArgumentNullValueException(nameof(proposedPrice));

        Status = ProposalStatus.Pending;
    }

    public void Accept() => Status = ProposalStatus.Accepted;

    public void Reject() => Status = ProposalStatus.Rejected;
}
