using System.Linq.Expressions;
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
}
