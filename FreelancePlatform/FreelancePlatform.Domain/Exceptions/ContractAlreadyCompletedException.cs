using FreelancePlatform.Domain.Base;

namespace FreelancePlatform.Domain.Exceptions;

/// <summary>
/// Возникает при повторной попытке завершить контракт.
/// </summary>
public sealed class ContractAlreadyCompletedException : DomainException
{
    public Guid ContractId { get; }
    public DateTime? CompletedAt { get; }

    public ContractAlreadyCompletedException(Guid contractId, DateTime? completedAt)
        : base(
            $"Контракт №{contractId} уже завершен" +
            (completedAt.HasValue ? $" ({completedAt.Value:G})" : "") +
            ". Повторное завершение невозможно.")
    {
        ContractId = contractId;
        CompletedAt = completedAt;
    }
}
