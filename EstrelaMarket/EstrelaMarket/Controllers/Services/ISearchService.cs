using EstrelaMarket.Models.DTOs;

namespace EstrelaMarket.Controllers.Services;

public interface ISearchService<T>
{
    public Task<List<T>> CustomSearchAsync(string? searchTerm, int limit = 20);
}
