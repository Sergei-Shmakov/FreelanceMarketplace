using FreelancePlatform.Domain.Base;
using FreelancePlatform.Domain.Enums;
using FreelancePlatform.Domain.Exceptions;

namespace FreelancePlatform.Domain.Entities;

public class Contract : Entity<int>
{
    public Order Order { get; private set; }
    public User Client { get; private set; }
    public User Freelancer { get; private set; }
    public ContractStatus Status { get; private set; }
    public DateTime StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    // Используется ORM при загрузке контракта из базы данных.
    private Contract() : base()
    {
        Order = null!;
        Client = null!;
        Freelancer = null!;
    }

    public Contract(
        int id,
        Order order,
        User client,
        User freelancer) : base(id)
    {
        Order = order ?? throw new ArgumentNullValueException(nameof(order));
        Client = client ?? throw new ArgumentNullValueException(nameof(client));
        Freelancer = freelancer ?? throw new ArgumentNullValueException(nameof(freelancer));

        if (order.Status != OrderStatus.InProgress)
        {
            throw new InvalidOperationException(
                "Контракт можно создать только для заказа, принятого в работу.");
        }

        if (client.Id != order.Client.Id)
        {
            throw new InvalidOperationException(
                "Заказчик контракта должен совпадать с заказчиком заказа.");
        }

        if (freelancer.Role != UserRole.Freelancer)
        {
            throw new InvalidUserRoleException(
                freelancer.Role,
                UserRole.Freelancer,
                "создание контракта");
        }

        var hasAcceptedProposal = order.Proposals.Any(proposal =>
            proposal.Freelancer.Id == freelancer.Id &&
            proposal.Status == ProposalStatus.Accepted);

        if (!hasAcceptedProposal)
        {
            throw new InvalidOperationException(
                "Для создания контракта необходимо принять отклик выбранного исполнителя.");
        }

        StartedAt = DateTime.UtcNow;
        Status = ContractStatus.InProgress;
    }

    public void Complete()
    {
        if (Status == ContractStatus.Completed)
            throw new ContractAlreadyCompletedException(Id, CompletedAt);

        if (Status == ContractStatus.Cancelled)
        {
            throw new InvalidOperationException(
                $"Нельзя завершить отменённый контракт №{Id}.");
        }

        // Заказ меняет состояние только в рамках завершения контракта.
        // Если заказ уже завершён отдельно или находится в другом статусе,
        // состояние контракта не изменяется.
        if (!Order.CompleteFromContract())
        {
            throw new InvalidOperationException(
                $"Заказ №{Order.Id} уже завершён, хотя контракт №{Id} ещё не завершён.");
        }

        Status = ContractStatus.Completed;
        CompletedAt = DateTime.UtcNow;
    }
}
