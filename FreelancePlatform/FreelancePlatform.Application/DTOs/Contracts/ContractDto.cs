using FreelancePlatform.Domain.Enums;

namespace FreelancePlatform.Application.DTOs.Contracts;

public sealed class ContractDto
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ClientId { get; set; }
    public int FreelancerId { get; set; }
    public ContractStatus Status { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
