using Cartly.Products.Core.Common;
using Cartly.Products.Core.DTOs;
using Cartly.Products.Core.ServiceContracts;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Cartly.Products.Api.ApiEndpoints;

public static class ProductServiceApiEndpoint
{
    public static IEndpointRouteBuilder MapProductApiEndpoint(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products");

        group.MapGet("/", GetProducts).WithName("GetProducts");
        group.MapGet("/search/product-id/{productId:guid}", GetProductByProductId).WithName("GetProductByProductId");
        group.MapGet("/search/{searchString}", SearchProducts).WithName("SearchProducts");
        group.MapPost("/", AddProduct).WithName("AddProduct");
        group.MapPut("/", UpdateProduct).WithName("UpdateProduct");
        group.MapDelete("/{productId:guid}", DeleteProduct).WithName("DeleteProduct");

        return app;
    }

    private static async Task<Results<Ok<PagedResult<ProductResponse>>, ValidationProblem>> GetProducts(
        IProductsService productsService, IValidator<PaginationParameters> validator,
        int pageNumber = 1, int pageSize = 10)
    {
        var pagination = new PaginationParameters(pageNumber, pageSize);
        var validation = await validator.ValidateAsync(pagination);
        if (!validation.IsValid) return TypedResults.ValidationProblem(validation.ToDictionary());

        return TypedResults.Ok(await productsService.GetProducts(pagination));
    }

    private static async Task<Results<Ok<ProductResponse>, NotFound<ProblemDetails>>> GetProductByProductId(
        IProductsService productsService, Guid productId)
    {
        var product = await productsService.GetProductByProductId(productId);
        return product is null ? ProductNotFound(productId) : TypedResults.Ok(product);
    }

    private static async Task<Results<Ok<PagedResult<ProductResponse>>, ValidationProblem>> SearchProducts(
        IProductsService productsService, IValidator<PaginationParameters> validator,
        string searchString, int pageNumber = 1, int pageSize = 10)
    {
        var pagination = new PaginationParameters(pageNumber, pageSize);
        var validation = await validator.ValidateAsync(pagination);
        if (!validation.IsValid) return TypedResults.ValidationProblem(validation.ToDictionary());

        return TypedResults.Ok(await productsService.SearchProducts(searchString, pagination));
    }

    private static async Task<Results<CreatedAtRoute<ProductResponse>, ValidationProblem>> AddProduct(
        ProductAddRequest productAddRequest, IProductsService productsService, IValidator<ProductAddRequest> validator)
    {
        var validation = await validator.ValidateAsync(productAddRequest);
        if (!validation.IsValid) return TypedResults.ValidationProblem(validation.ToDictionary());

        var created = await productsService.AddProduct(productAddRequest);
        return TypedResults.CreatedAtRoute(created, "GetProductByProductId", new { productId = created.ProductID });
    }

    private static async Task<Results<Ok<ProductResponse>, NotFound<ProblemDetails>, ValidationProblem>> UpdateProduct(
        ProductUpdateRequest productUpdateRequest, IProductsService productsService, IValidator<ProductUpdateRequest> validator)
    {
        var validation = await validator.ValidateAsync(productUpdateRequest);
        if (!validation.IsValid) return TypedResults.ValidationProblem(validation.ToDictionary());

        var updated = await productsService.UpdateProduct(productUpdateRequest);
        return updated is null ? ProductNotFound(productUpdateRequest.ProductID) : TypedResults.Ok(updated);
    }

    private static async Task<Results<NoContent, NotFound<ProblemDetails>>> DeleteProduct(
        IProductsService productsService, Guid productId)
    {
        var deleted = await productsService.DeleteProduct(productId);
        return deleted ? TypedResults.NoContent() : ProductNotFound(productId);
    }

    private static NotFound<ProblemDetails> ProductNotFound(Guid productId) =>
        TypedResults.NotFound(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Product not found",
            Detail = $"Product with ID {productId} was not found",
        });
}
