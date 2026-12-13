namespace FreelancePlatform.Application.DTOs.Reviews;

public sealed class CreateReviewDto
{
    public int Id { get; set; }
    public int ContractId { get; set; }
    public int ReviewerId { get; set; }
    public int TargetUserId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
}
