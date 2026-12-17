using FreelancePlatform.Domain.Enums;

namespace FreelancePlatform.Application.DTOs.Contracts;

public sealed class ContractDto
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid ClientId { get; set; }
    public Guid FreelancerId { get; set; }
    public ContractStatus Status { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
