namespace EstrelaMarket.Models.DTOs;

public class ProductDetailsDTO
{
    public int Id { get; set; }

    public string Name { get; set; } = "Não identificado";

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public int Sales { get; set; }

    public DateOnly LastRestockedAt { get; set; }

    public bool IsActive { get; set; }

}
