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

        // Сначала проверяем и завершаем заказ, чтобы контракт не получил
        // статус Completed, если заказ не может быть завершён.
        if (!Order.Complete())
        {
            throw new InvalidOperationException(
                $"Заказ №{Order.Id} уже завершён, хотя контракт №{Id} ещё не завершён.");
        }

        Status = ContractStatus.Completed;
        CompletedAt = DateTime.UtcNow;
    }
}
