using EstrelaMarket.Models;
using EstrelaMarket.Models.DTOs;
using System.Linq.Expressions;

namespace EstrelaMarket.Controllers.Services;

public interface ISearchService<T>
{
    public Task<List<T>> CustomSearchAsync(string? searchTerm, int limit = 20);
}
