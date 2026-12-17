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
        Client = client ?? throw new ArgumentNullValueException(nameof(client));

        if (Client.Role != UserRole.Client)
            throw new InvalidUserRoleException(Client.Role, UserRole.Client, "создание заказа");

        Title = title ?? throw new ArgumentNullValueException(nameof(title));
        Description = description ?? throw new ArgumentNullValueException(nameof(description));
        Budget = budget ?? throw new ArgumentNullValueException(nameof(budget));
        Category = category ?? throw new ArgumentNullValueException(nameof(category));

        Status = OrderStatus.Open;
    }

    public void AddProposal(Proposal proposal)
    {
        if (proposal is null)
            throw new ArgumentNullValueException(nameof(proposal));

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

    public bool RejectProposal(Proposal proposal)
    {
        if (proposal is null)
            throw new ArgumentNullValueException(nameof(proposal));

        if (Status != OrderStatus.Open)
            throw new OrderClosedException(Id, Status);

        if (proposal.Order.Id != Id)
            throw new ProposalNotFoundException(proposal.Id, Id);

        var storedProposal = _proposals.FirstOrDefault(
            existing => existing.Id == proposal.Id && existing.Order.Id == Id);

        if (storedProposal is null)
            throw new ProposalNotFoundException(proposal.Id, Id);

        return storedProposal.RejectFromOrder();
    }

    public Contract AcceptProposal(Proposal proposal, int contractId)
    {
        if (proposal is null)
            throw new ArgumentNullValueException(nameof(proposal));

        if (Status != OrderStatus.Open)
            throw new OrderClosedException(Id, Status);

        if (proposal.Order.Id != Id)
            throw new ProposalNotFoundException(proposal.Id, Id);

        var storedProposal = _proposals.FirstOrDefault(
            existing => existing.Id == proposal.Id && existing.Order.Id == Id);

        if (storedProposal is null)
            throw new ProposalNotFoundException(proposal.Id, Id);

        if (!storedProposal.AcceptFromOrder())
        {
            throw new InvalidOperationException(
                $"Отклик №{storedProposal.Id} уже был принят.");
        }

        // После выбора исполнителя остальные ожидающие отклики
        // больше не могут оставаться активными.
        foreach (var otherProposal in _proposals.Where(
                     existing => existing.Id != storedProposal.Id &&
                                 existing.Status == ProposalStatus.Pending))
        {
            otherProposal.RejectFromOrder();
        }

        Status = OrderStatus.InProgress;

        return new Contract(contractId, this, Client, storedProposal.Freelancer);
    }

    /// <summary>
    /// Заказ нельзя завершить напрямую. Завершение выполняется контрактом,
    /// чтобы статусы заказа и контракта всегда оставались согласованными.
    /// </summary>
    [Obsolete("Завершайте заказ через Contract.Complete().")]
    public bool Complete()
    {
        throw new InvalidOperationException(
            "Заказ нельзя завершить напрямую. Используйте Contract.Complete().");
    }

    /// <summary>
    /// Завершает заказ из операции завершения связанного контракта.
    /// Возвращает false, если заказ уже завершён.
    /// </summary>
    internal bool CompleteFromContract()
    {
        if (Status == OrderStatus.Completed)
            return false;

        if (Status != OrderStatus.InProgress)
        {
            throw new InvalidOperationException(
                $"Нельзя завершить заказ №{Id} со статусом '{Status}'. " +
                "Заказ должен находиться в работе.");
        }

        Status = OrderStatus.Completed;
        return true;
    }
}
