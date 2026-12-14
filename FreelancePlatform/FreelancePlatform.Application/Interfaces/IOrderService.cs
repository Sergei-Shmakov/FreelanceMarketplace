using FreelancePlatform.Application.DTOs.Contracts;
using FreelancePlatform.Application.DTOs.Orders;
using FreelancePlatform.Application.DTOs.Proposals;

namespace FreelancePlatform.Application.Interfaces;

public interface IOrderService
{
    Task<OrderDto> CreateAsync(CreateOrderDto dto, CancellationToken cancellationToken);
    Task<OrderDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<OrderDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<ProposalDto> AddProposalAsync(CreateProposalDto dto, CancellationToken cancellationToken);
    Task<ProposalDto> RejectProposalAsync(
        int orderId,
        int proposalId,
        int clientId,
        CancellationToken cancellationToken);
    Task<ContractDto> AcceptProposalAsync(
        int orderId,
        int proposalId,
        int clientId,
        int contractId,
        CancellationToken cancellationToken);
}
