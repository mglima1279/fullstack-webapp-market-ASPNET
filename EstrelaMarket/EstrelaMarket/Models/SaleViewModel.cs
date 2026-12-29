using EstrelaMarket.Models.DTOs;

namespace EstrelaMarket.Models;

public class SaleViewModel
{
    public List<CartItemDTO> Items { get; set; } = new List<CartItemDTO>();
    public List<CartItemDTO> SearchItems { get; set; } = new List<CartItemDTO>();

    public decimal Total { get; set; }
    public string? Search { get; set; }
}
