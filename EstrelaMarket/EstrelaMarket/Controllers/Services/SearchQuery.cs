using EstrelaMarket.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EstrelaMarket.Controllers.Services;

public static class SearchQuery
{
    public static async Task<PagedResult<TResult>> ExecuteAsync<TEntity, TResult>(
    IQueryable<TEntity> query,
    Expression<Func<TEntity, bool>>? filter,
    Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy,
    Expression<Func<TEntity, TResult>> selector,
    int page = 1,
    int pageSize = 20)
    {
        if (filter != null)
            query = query.Where(filter);

        var total = await query.CountAsync();
        var info = new Pagination(1, pageSize, total);
        info = info with { Page = Math.Clamp(page, 1, info.TotalPages) };

        var items = await orderBy(query)
            .Skip((info.Page - 1) * pageSize)
            .Take(pageSize)
            .Select(selector)
            .ToListAsync();

        return new PagedResult<TResult>(items, info);
    }
}
