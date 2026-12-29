namespace Cartly.Products.Core.Common;

/// <summary>Offset-pagination request. Validated by <c>PaginationParametersValidator</c> (page ≥ 1, size 1–50).</summary>
public record PaginationParameters(int PageNumber = 1, int PageSize = 10)
{
    public const int MaxPageSize = 50;
}
