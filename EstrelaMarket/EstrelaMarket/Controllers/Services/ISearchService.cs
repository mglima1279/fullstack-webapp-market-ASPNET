using EstrelaMarket.Models;
using EstrelaMarket.Models.DTOs;
using System.Linq.Expressions;

namespace EstrelaMarket.Controllers.Services;

public interface ISearchService<T>
{
    Task<PagedResult<T>> CustomSearchAsync(string? searchTerm, int page = 1, int pageSize = 20);
}
