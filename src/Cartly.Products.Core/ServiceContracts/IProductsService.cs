using Cartly.Products.Core.Common;
using Cartly.Products.Core.DTOs;

namespace Cartly.Products.Core.ServiceContracts;

/// <summary>
/// Business operations on products. Works only with DTOs; requests are expected to be validated by the caller.
/// </summary>
public interface IProductsService
{
    /// <summary>Returns one page of products, ordered by product name.</summary>
    Task<PagedResult<ProductResponse>> GetProducts(PaginationParameters pagination);

    /// <summary>Returns the product with the given ID, or <c>null</c>.</summary>
    Task<ProductResponse?> GetProductByProductId(Guid productId);

    /// <summary>
    /// Case-insensitive "contains" search on product name or category.
    /// Returns an empty page when <paramref name="searchString"/> is blank.
    /// </summary>
    Task<PagedResult<ProductResponse>> SearchProducts(string searchString, PaginationParameters pagination);

    /// <summary>Creates a product with a new ID and returns it.</summary>
    Task<ProductResponse> AddProduct(ProductAddRequest request);

    /// <summary>Updates the product; returns <c>null</c> if it does not exist.</summary>
    Task<ProductResponse?> UpdateProduct(ProductUpdateRequest request);

    /// <summary>Deletes the product; returns <c>false</c> if it does not exist.</summary>
    Task<bool> DeleteProduct(Guid productId);
}
