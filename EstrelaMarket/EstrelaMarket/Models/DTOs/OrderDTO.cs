namespace EstrelaMarket.Models.DTOs;

public class OrderDTO
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User AuthorizingUser { get; set; } = null!;

    public decimal TotalAmount { get; set; }

    public List<OrderItem> OrderItems { get; set; } = [];
}
