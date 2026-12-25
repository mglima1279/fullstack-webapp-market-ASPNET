namespace EstrelaMarket.Models.DTOs;

public class ProductDetailsDTO
{
    public string Name { get; set; } = "Não identificado";

    public string? Description { get; set; } = "Sem descrição";

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public int Sales { get; set; }

    public DateOnly LastRestockedAt { get; set; }

    public bool IsActive { get; set; }

}
