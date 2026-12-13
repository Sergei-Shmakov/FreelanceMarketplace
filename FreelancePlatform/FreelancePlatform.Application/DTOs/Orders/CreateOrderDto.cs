namespace FreelancePlatform.Application.DTOs.Orders;

public sealed class CreateOrderDto
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public string Category { get; set; } = string.Empty;
}
