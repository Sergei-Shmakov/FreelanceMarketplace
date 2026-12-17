using FreelancePlatform.Domain.Base;

namespace FreelancePlatform.Domain.Exceptions;

/// <summary>
/// Возникает, когда отклик отсутствует среди откликов указанного заказа.
/// </summary>
public sealed class ProposalNotFoundException : DomainException
{
    public Guid ProposalId { get; }
    public Guid OrderId { get; }

    public ProposalNotFoundException(Guid proposalId, Guid orderId)
        : base(
            $"Отклик №{proposalId} не найден среди откликов заказа №{orderId}. " +
            "Невозможно обработать несуществующий отклик.")
    {
        ProposalId = proposalId;
        OrderId = orderId;
    }
}
