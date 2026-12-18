using FreelancePlatform.Application.DTOs.Contracts;
using FreelancePlatform.Application.DTOs.Orders;
using FreelancePlatform.Application.DTOs.Proposals;

namespace FreelancePlatform.Application.Interfaces;

public interface IOrderService
{
    Task<OrderDto> CreateAsync(CreateOrderDto dto, CancellationToken cancellationToken);
    Task<OrderDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<OrderDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<ProposalDto> AddProposalAsync(CreateProposalDto dto, CancellationToken cancellationToken);
    Task<ProposalDto> RejectProposalAsync(Guid orderId, Guid proposalId, Guid clientId, CancellationToken cancellationToken);
    Task<ContractDto> AcceptProposalAsync(Guid orderId, Guid proposalId, Guid clientId, CancellationToken cancellationToken);
}
