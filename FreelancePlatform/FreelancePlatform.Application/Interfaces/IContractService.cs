using FreelancePlatform.Application.DTOs.Contracts;

namespace FreelancePlatform.Application.Interfaces;

public interface IContractService
{
    Task<ContractDto> CompleteAsync(Guid contractId, Guid clientId, CancellationToken cancellationToken);
}
