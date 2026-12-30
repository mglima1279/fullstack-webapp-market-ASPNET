using EstrelaMarket.Models.DTOs;

namespace EstrelaMarket.Controllers.Services;

public interface IOrderService
{
    public Task<List<OrderDTO>> SearchOrdersAsync(string? searchTerm, int limit = 20);
}