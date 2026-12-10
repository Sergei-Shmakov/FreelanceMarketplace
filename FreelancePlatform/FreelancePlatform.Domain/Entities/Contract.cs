using FreelancePlatform.Domain.Base;
using FreelancePlatform.Domain.Enums;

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
        Order = order;
        Client = client;
        Freelancer = freelancer;

        StartedAt = DateTime.UtcNow;
        Status = ContractStatus.InProgress;
    }

    public void Complete()
    {
        Status = ContractStatus.Completed;
        CompletedAt = DateTime.UtcNow;

        Order.Complete();
    }
}
