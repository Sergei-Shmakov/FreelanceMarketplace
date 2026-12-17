namespace FreelancePlatform.Application.DTOs.Proposals;

public sealed class CreateProposalDto
{
    public Guid OrderId { get; set; }
    public Guid FreelancerId { get; set; }
    public string Message { get; set; } = string.Empty;
    public decimal ProposedPrice { get; set; }
}
