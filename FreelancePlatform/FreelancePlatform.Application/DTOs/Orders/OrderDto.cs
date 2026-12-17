using FreelancePlatform.Application.DTOs.Proposals;
using FreelancePlatform.Domain.Enums;

namespace FreelancePlatform.Application.DTOs.Orders;

public sealed class OrderDto
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public string Category { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public IReadOnlyCollection<ProposalDto> Proposals { get; set; } = Array.Empty<ProposalDto>();
}
