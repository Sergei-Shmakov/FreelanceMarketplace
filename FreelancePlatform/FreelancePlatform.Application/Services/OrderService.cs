using AutoMapper;
using FreelancePlatform.Application.DTOs.Contracts;
using FreelancePlatform.Application.DTOs.Orders;
using FreelancePlatform.Application.DTOs.Proposals;
using FreelancePlatform.Application.Interfaces;
using FreelancePlatform.Domain.Entities;
using FreelancePlatform.Domain.Repositories.Abstractions;

namespace FreelancePlatform.Application.Services;

public sealed class OrderService(
    IOrderRepository orderRepository,
    IUserRepository userRepository,
    IContractRepository contractRepository,
    IMapper mapper) : IOrderService
{
    public async Task<OrderDto> CreateAsync(
        CreateOrderDto dto,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var client = await userRepository.GetByIdAsync(dto.ClientId, cancellationToken)
            ?? throw new KeyNotFoundException($"Заказчик с ID={dto.ClientId} не найден.");

        var order = mapper.Map<Order>(dto, options =>
            options.Items["Client"] = client);

        var createdOrder = await orderRepository.AddAsync(order, cancellationToken);

        if (createdOrder is null)
            throw new InvalidOperationException("Не удалось сохранить заказ.");

        return mapper.Map<OrderDto>(createdOrder);
    }

    public async Task<OrderDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdAsync(id, cancellationToken);
        return order is null ? null : mapper.Map<OrderDto>(order);
    }

    public async Task<IReadOnlyCollection<OrderDto>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var orders = await orderRepository.GetAllAsync(cancellationToken, asNoTracking: true);
        return mapper.Map<IReadOnlyCollection<OrderDto>>(orders);
    }

    public async Task<ProposalDto> AddProposalAsync(
        CreateProposalDto dto,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var order = await orderRepository.GetByIdAsync(dto.OrderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Заказ с ID={dto.OrderId} не найден.");

        var freelancer = await userRepository.GetByIdAsync(dto.FreelancerId, cancellationToken)
            ?? throw new KeyNotFoundException($"Исполнитель с ID={dto.FreelancerId} не найден.");

        var proposal = mapper.Map<Proposal>(dto, options =>
        {
            options.Items["Order"] = order;
            options.Items["Freelancer"] = freelancer;
        });

        order.AddProposal(proposal);

        if (!await orderRepository.UpdateAsync(order, cancellationToken))
            throw new InvalidOperationException("Не удалось сохранить отклик.");

        return mapper.Map<ProposalDto>(proposal);
    }

    public async Task<ProposalDto> RejectProposalAsync(
        int orderId,
        int proposalId,
        int clientId,
        CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdAsync(orderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Заказ с ID={orderId} не найден.");

        if (order.Client.Id != clientId)
            throw new UnauthorizedAccessException("Отклонять отклики может только заказчик этого заказа.");

        var proposal = order.Proposals.FirstOrDefault(item => item.Id == proposalId)
            ?? throw new KeyNotFoundException(
                $"Отклик с ID={proposalId} не найден в заказе с ID={orderId}.");

        var statusChanged = order.RejectProposal(proposal);

        if (statusChanged &&
            !await orderRepository.UpdateAsync(order, cancellationToken))
        {
            throw new InvalidOperationException("Не удалось сохранить отклонение отклика.");
        }

        return mapper.Map<ProposalDto>(proposal);
    }

    public async Task<ContractDto> AcceptProposalAsync(
        int orderId,
        int proposalId,
        int clientId,
        int contractId,
        CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdAsync(orderId, cancellationToken)
            ?? throw new KeyNotFoundException($"Заказ с ID={orderId} не найден.");

        if (order.Client.Id != clientId)
            throw new UnauthorizedAccessException("Принимать отклики может только заказчик этого заказа.");

        var proposal = order.Proposals.FirstOrDefault(item => item.Id == proposalId)
            ?? throw new KeyNotFoundException(
                $"Отклик с ID={proposalId} не найден в заказе с ID={orderId}.");

        var contract = order.AcceptProposal(proposal, contractId);

        // Репозитории должны использовать один scoped ApplicationDbContext.
        // AddAsync сохраняет контракт и отслеживаемые изменения заказа/отклика одним SaveChanges.
        var createdContract = await contractRepository.AddAsync(contract, cancellationToken);

        if (createdContract is null)
            throw new InvalidOperationException("Не удалось сохранить контракт.");

        return mapper.Map<ContractDto>(createdContract);
    }
}
