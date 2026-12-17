using FreelancePlatform.Domain.Base;

namespace FreelancePlatform.Domain.Exceptions;

/// <summary>
/// Возникает, когда исполнитель повторно отправляет отклик на один заказ.
/// </summary>
public sealed class DuplicateProposalException : DomainException
{
    public Guid OrderId { get; }
    public Guid FreelancerId { get; }

    public DuplicateProposalException(Guid orderId, Guid freelancerId)
        : base(
            $"Исполнитель с ID {freelancerId} уже отправил отклик на заказ №{orderId}. " +
            "Повторная отправка отклика запрещена.")
    {
        OrderId = orderId;
        FreelancerId = freelancerId;
    }
}
