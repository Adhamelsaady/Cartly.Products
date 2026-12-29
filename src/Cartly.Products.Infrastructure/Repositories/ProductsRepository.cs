using System.Linq.Expressions;
using Cartly.Products.Core.Common;
using Cartly.Products.Core.Entities;
using Cartly.Products.Core.RepositoryContracts;
using Cartly.Products.Infrastructure.DbContext;
using Microsoft.EntityFrameworkCore;

namespace Cartly.Products.Infrastructure.Repositories;

public class ProductsRepository(ApplicationDbContext dbContext) : IProductsRepository
{
    public async Task<IEnumerable<Product>> GetProducts()
    {
        return await dbContext.Products
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Product>> GetProductsByCondition(Expression<Func<Product, bool>> condition)
    {
        return await dbContext.Products
            .AsNoTracking()
            .Where(condition)
            .ToListAsync();
    }

    public Task<PagedResult<Product>> GetProductsPaged(PaginationParameters pagination)
    {
        return ToPagedResultAsync(dbContext.Products.AsNoTracking(), pagination);
    }

    public Task<PagedResult<Product>> GetProductsByConditionPaged(
        Expression<Func<Product, bool>> condition, PaginationParameters pagination)
    {
        return ToPagedResultAsync(dbContext.Products.AsNoTracking().Where(condition), pagination);
    }

    public async Task<Product?> GetProductByCondition(Expression<Func<Product, bool>> condition)
    {
        return await dbContext.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(condition);
    }

    public async Task<Product> AddProduct(Product product)
    {
        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync();
        return product;
    }

    public async Task<Product?> UpdateProduct(Product product)
    {
        var existing = await dbContext.Products
            .FirstOrDefaultAsync(p => p.ProductID == product.ProductID);

        if (existing is null)
        {
            return null;
        }

        existing.ProductName = product.ProductName;
        existing.Category = product.Category;
        existing.UnitPrice = product.UnitPrice;
        existing.QuantityInStock = product.QuantityInStock;

        await dbContext.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteProduct(Guid productId)
    {
        var affectedRows = await dbContext.Products
            .Where(p => p.ProductID == productId)
            .ExecuteDeleteAsync();

        return affectedRows > 0;
    }

    // Count + one ordered page, both executed in SQL. The fixed order keeps pages stable.
    private static async Task<PagedResult<Product>> ToPagedResultAsync(
        IQueryable<Product> query, PaginationParameters pagination)
    {
        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(p => p.ProductName)
            .ThenBy(p => p.ProductID)
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return new PagedResult<Product>(items, pagination.PageNumber, pagination.PageSize, totalCount);
    }
}
