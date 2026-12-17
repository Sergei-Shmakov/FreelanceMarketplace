using FreelancePlatform.Domain.Enums;

namespace FreelancePlatform.Application.DTOs.Proposals;

public sealed class ProposalDto
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid FreelancerId { get; set; }
    public string FreelancerName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public decimal ProposedPrice { get; set; }
    public ProposalStatus Status { get; set; }
}
