using EstrelaMarket.Models.DTOs;

namespace EstrelaMarket.Models;

public class OrderViewModel
{
    public List<OrderDTO> Items { get; set; } = [];
    public Pagination Pagination { get; set; } = new(1, 20, 0);
    public string? Search { get; set; }
}
