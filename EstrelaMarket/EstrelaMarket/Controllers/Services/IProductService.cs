using EstrelaMarket.Models.DTOs;

namespace EstrelaMarket.Controllers.Services;

public interface IProductService
{
    public Task<List<CartItemDTO>> SearchProductsAsync(string? searchTerm, int limit = 20);
}
