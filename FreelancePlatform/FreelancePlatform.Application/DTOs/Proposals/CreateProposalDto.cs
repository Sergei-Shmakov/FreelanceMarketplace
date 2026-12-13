namespace FreelancePlatform.Application.DTOs.Proposals;

public sealed class CreateProposalDto
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int FreelancerId { get; set; }
    public string Message { get; set; } = string.Empty;
    public decimal ProposedPrice { get; set; }
}
