using System.Linq.Expressions;
using Cartly.Products.Core.Common;
using Cartly.Products.Core.Entities;

namespace Cartly.Products.Core.RepositoryContracts;

/// <summary>
/// Persistence contract for <see cref="Product"/>. Implemented in the Infrastructure layer.
/// </summary>
public interface IProductsRepository
{
    /// <summary>Returns all products.</summary>
    Task<IEnumerable<Product>> GetProducts();

    /// <summary>Returns every product matching <paramref name="condition"/>.</summary>
    Task<IEnumerable<Product>> GetProductsByCondition(Expression<Func<Product, bool>> condition);

    /// <summary>Returns one page of all products, ordered by <c>ProductName</c> then <c>ProductID</c>.</summary>
    Task<PagedResult<Product>> GetProductsPaged(PaginationParameters pagination);

    /// <summary>Returns one page of products matching <paramref name="condition"/>, ordered by <c>ProductName</c> then <c>ProductID</c>.</summary>
    Task<PagedResult<Product>> GetProductsByConditionPaged(Expression<Func<Product, bool>> condition, PaginationParameters pagination);

    /// <summary>Returns the first product matching <paramref name="condition"/>, or <c>null</c>.</summary>
    Task<Product?> GetProductByCondition(Expression<Func<Product, bool>> condition);

    /// <summary>Inserts <paramref name="product"/> (its <c>ProductID</c> must already be set) and returns it.</summary>
    Task<Product> AddProduct(Product product);

    /// <summary>Updates the product with the same <c>ProductID</c>; returns <c>null</c> if it does not exist.</summary>
    Task<Product?> UpdateProduct(Product product);

    /// <summary>Deletes the product; returns <c>false</c> if it does not exist.</summary>
    Task<bool> DeleteProduct(Guid productId);
}
