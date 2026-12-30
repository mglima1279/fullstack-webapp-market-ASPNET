namespace EstrelaMarket.Models;

public record Pagination(int Page, int PageSize, int TotalCount)
{
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
}

public record PagedResult<T>(List<T> Items, Pagination Pagination);