using FreelancePlatform.Domain.Base;
using FreelancePlatform.Domain.Enums;

namespace FreelancePlatform.Domain.Exceptions;

/// <summary>
/// Возникает при попытке отправить или обработать отклик для закрытого заказа.
/// </summary>
public sealed class OrderClosedException : DomainException
{
    public Guid OrderId { get; }
    public OrderStatus Status { get; }

    public OrderClosedException(Guid orderId, OrderStatus status)
        : base(
            $"Невозможно отправить отклик на заказ №{orderId}. " +
            $"Текущий статус заказа: '{status}'. Отклики принимаются только для открытых заказов.")
    {
        OrderId = orderId;
        Status = status;
    }
}
