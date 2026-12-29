namespace Cartly.Products.Core.Common;

/// <summary>One page of items plus the paging metadata.</summary>
public record PagedResult<T>(IReadOnlyList<T> Items, int PageNumber, int PageSize, int TotalCount)
{
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;

    public static PagedResult<T> Empty(PaginationParameters pagination) =>
        new([], pagination.PageNumber, pagination.PageSize, 0);

    /// <summary>Converts the items while keeping the paging metadata.</summary>
    public PagedResult<TOut> Map<TOut>(Func<IReadOnlyList<T>, IReadOnlyList<TOut>> map) =>
        new(map(Items), PageNumber, PageSize, TotalCount);
}
