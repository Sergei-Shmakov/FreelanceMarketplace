using FreelancePlatform.Domain.Base;

namespace FreelancePlatform.Domain.Exceptions;

/// <summary>
/// Исключение, возникающее при нарушении правил создания или добавления отзыва.
/// Сохраняет идентификаторы связанных сущностей для обработки ошибки вызывающим кодом.
/// </summary>
public sealed class InvalidReviewException : DomainException
{
    public Guid? ContractId { get; }
    public Guid? ReviewerId { get; }
    public Guid? TargetUserId { get; }

    public InvalidReviewException(
        string message,
        Guid? contractId = null,
        Guid? reviewerId = null,
        Guid? targetUserId = null)
        : base(message)
    {
        ContractId = contractId;
        ReviewerId = reviewerId;
        TargetUserId = targetUserId;
    }
}
