using EstrelaMarket.Models.DTOs;

namespace EstrelaMarket.Models;

public class SaleViewModel
{
    public List<CartItemDTO> Items { get; set; } = new List<CartItemDTO>();
    public List<CartItemDTO> SearchItems { get; set; } = new List<CartItemDTO>();
    public decimal Total => Items.Sum(i => i.Price * i.Quantity);
    public string? Search { get; set; }
}
