using FreelancePlatform.Domain.Enums;

namespace FreelancePlatform.Application.DTOs.Proposals;

public sealed class ProposalDto
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int FreelancerId { get; set; }
    public string FreelancerName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public decimal ProposedPrice { get; set; }
    public ProposalStatus Status { get; set; }
}
