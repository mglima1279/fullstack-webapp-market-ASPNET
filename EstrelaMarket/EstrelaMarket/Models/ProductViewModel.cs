using EstrelaMarket.Models.DTOs;

namespace EstrelaMarket.Models;

public class ProductViewModel
{
    public List<ProductDetailsDTO> Products { get; set; } = new List<ProductDetailsDTO>();
    public string? Search { get; set; }
}
