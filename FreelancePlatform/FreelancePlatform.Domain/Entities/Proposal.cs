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

        if (Freelancer.Role != UserRole.Freelancer)
        {
            throw new InvalidUserRoleException(
                Freelancer.Role,
                UserRole.Freelancer,
                "отправка отклика");
        }

        Message = message ?? throw new ArgumentNullValueException(nameof(message));
        ProposedPrice = proposedPrice ?? throw new ArgumentNullValueException(nameof(proposedPrice));

        Status = ProposalStatus.Pending;
    }

    /// <summary>
    /// Принятие отклика выполняется через Order.AcceptProposal,
    /// поскольку оно одновременно создаёт контракт и меняет статус заказа.
    /// </summary>
    public bool Accept()
    {
        if (Status == ProposalStatus.Accepted)
            return false;

        throw new InvalidOperationException(
            "Принимайте отклик через метод AcceptProposal связанного заказа.");
    }

    /// <summary>
    /// Отклонение отклика выполняется через связанный заказ.
    /// </summary>
    public bool Reject()
    {
        if (Status == ProposalStatus.Rejected)
            return false;

        if (Status == ProposalStatus.Accepted)
        {
            throw new InvalidOperationException(
                $"Нельзя отклонить уже принятый отклик №{Id}.");
        }

        return Order.RejectProposal(this);
    }

    internal bool AcceptFromOrder()
    {
        if (Status == ProposalStatus.Accepted)
            return false;

        if (Status != ProposalStatus.Pending)
        {
            throw new InvalidOperationException(
                $"Нельзя принять отклик №{Id} со статусом '{Status}'.");
        }

        if (Order.Status != OrderStatus.Open)
            throw new OrderClosedException(Order.Id, Order.Status);

        Status = ProposalStatus.Accepted;
        return true;
    }

    internal bool RejectFromOrder()
    {
        if (Status == ProposalStatus.Rejected)
            return false;

        if (Status != ProposalStatus.Pending)
        {
            throw new InvalidOperationException(
                $"Нельзя отклонить отклик №{Id} со статусом '{Status}'.");
        }

        Status = ProposalStatus.Rejected;
        return true;
    }
}
