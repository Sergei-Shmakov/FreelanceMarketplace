using FreelancePlatform.Domain.Base;
using FreelancePlatform.Domain.Enums;
using FreelancePlatform.Domain.Exceptions;
using FreelancePlatform.ValueObjects.Objects;

namespace FreelancePlatform.Domain.Entities;

public class Order : Entity<int>
{
    private readonly List<Proposal> _proposals = [];

    public User Client { get; private set; }
    public Title Title { get; private set; }
    public Description Description { get; private set; }
    public Money Budget { get; private set; }
    public CategoryName Category { get; private set; }

    public OrderStatus Status { get; private set; }

    public IReadOnlyCollection<Proposal> Proposals => _proposals.AsReadOnly();

    // Используется ORM при загрузке заказа из базы данных.
    private Order() : base()
    {
        Client = null!;
        Title = null!;
        Description = null!;
        Budget = null!;
        Category = null!;
    }

    public Order(
        int id,
        User client,
        Title title,
        Description description,
        Money budget,
        CategoryName category) : base(id)
    {
        Client = client;
        Title = title;
        Description = description;
        Budget = budget;
        Category = category;

        Status = OrderStatus.Open;
    }

    public void AddProposal(Proposal proposal)
    {
        ArgumentNullException.ThrowIfNull(proposal);

        if (Status != OrderStatus.Open)
            throw new OrderClosedException(Id, Status);

        if (proposal.Order.Id != Id)
        {
            throw new ArgumentException(
                "Отклик должен относиться к этому заказу.",
                nameof(proposal));
        }

        if (_proposals.Any(existing =>
                existing.Freelancer.Id == proposal.Freelancer.Id))
        {
            throw new DuplicateProposalException(Id, proposal.Freelancer.Id);
        }

        _proposals.Add(proposal);
    }

    public Contract AcceptProposal(Proposal proposal, int contractId)
    {
        ArgumentNullException.ThrowIfNull(proposal);

        if (Status != OrderStatus.Open)
            throw new OrderClosedException(Id, Status);

        var storedProposal = _proposals.FirstOrDefault(
            existing => existing.Id == proposal.Id && existing.Order.Id == Id);

        if (storedProposal is null)
            throw new ProposalNotFoundException(proposal.Id, Id);

        storedProposal.Accept();
        Status = OrderStatus.InProgress;

        return new Contract(contractId, this, Client, storedProposal.Freelancer);
    }

    public void Complete()
    {
        Status = OrderStatus.Completed;
    }
}
