using EstrelaMarket.Models.DTOs;

namespace EstrelaMarket.Models;

public class SaleViewModel
{
    public List<CartItemDTO> Items { get; set; } = [];
    public List<CartItemDTO> SearchItems { get; set; } = [];
    public decimal Total => Items.Sum(i => i.Price * i.Quantity);
    public string? Search { get; set; }
}
