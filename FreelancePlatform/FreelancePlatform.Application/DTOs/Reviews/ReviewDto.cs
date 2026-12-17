namespace FreelancePlatform.Application.DTOs.Reviews;

public sealed class ReviewDto
{
    public Guid Id { get; set; }
    public Guid ContractId { get; set; }
    public Guid ReviewerId { get; set; }
    public Guid TargetUserId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
}
