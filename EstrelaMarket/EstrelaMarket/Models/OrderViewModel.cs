using EstrelaMarket.Models.DTOs;

namespace EstrelaMarket.Models;

public class OrderViewModel
{
    public List<OrderDTO> Items { get; set; } = [];
    public string? Search { get; set; }
}
