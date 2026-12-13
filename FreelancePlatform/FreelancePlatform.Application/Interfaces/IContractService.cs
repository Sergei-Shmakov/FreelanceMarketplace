using FreelancePlatform.Application.DTOs.Contracts;

namespace FreelancePlatform.Application.Interfaces;

public interface IContractService
{
    Task<ContractDto> CompleteAsync(int contractId, CancellationToken cancellationToken);
}
