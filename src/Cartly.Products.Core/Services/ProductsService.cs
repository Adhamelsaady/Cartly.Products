using Cartly.Products.Core.Common;
using Cartly.Products.Core.DTOs;
using Cartly.Products.Core.Entities;
using Cartly.Products.Core.RepositoryContracts;
using Cartly.Products.Core.ServiceContracts;
using MapsterMapper;

namespace Cartly.Products.Core.Services;

public class ProductsService(IProductsRepository productsRepository, IMapper mapper) : IProductsService
{
    public async Task<PagedResult<ProductResponse>> GetProducts(PaginationParameters pagination)
    {
        var page = await productsRepository.GetProductsPaged(pagination);
        return page.Map(MapItems);
    }

    public async Task<ProductResponse?> GetProductByProductId(Guid productId)
    {
        var product = await productsRepository.GetProductByCondition(p => p.ProductID == productId);
        return product is null ? null : mapper.Map<ProductResponse>(product);
    }

    public async Task<PagedResult<ProductResponse>> SearchProducts(string searchString, PaginationParameters pagination)
    {
        if (string.IsNullOrWhiteSpace(searchString))
        {
            return PagedResult<ProductResponse>.Empty(pagination);
        }

        // PostgreSQL comparisons are case-sensitive, so lower-case both sides (translated to lower(...)).
        var term = searchString.Trim().ToLower();

        var page = await productsRepository.GetProductsByConditionPaged(
            p => p.ProductName.ToLower().Contains(term) || p.Category.ToLower().Contains(term),
            pagination);

        return page.Map(MapItems);
    }

    public async Task<ProductResponse> AddProduct(ProductAddRequest request)
    {
        var product = mapper.Map<Product>(request);
        product.ProductID = Guid.NewGuid();

        var added = await productsRepository.AddProduct(product);
        return mapper.Map<ProductResponse>(added);
    }

    public async Task<ProductResponse?> UpdateProduct(ProductUpdateRequest request)
    {
        var product = mapper.Map<Product>(request);

        var updated = await productsRepository.UpdateProduct(product);
        return updated is null ? null : mapper.Map<ProductResponse>(updated);
    }

    public Task<bool> DeleteProduct(Guid productId)
    {
        return productsRepository.DeleteProduct(productId);
    }

    private IReadOnlyList<ProductResponse> MapItems(IReadOnlyList<Product> products) =>
        mapper.Map<List<ProductResponse>>(products);
}
