namespace Cartly.Products.Core.DTOs;

public record ProductUpdateRequest(
    Guid ProductID,
    string ProductName,
    string Category,
    double? UnitPrice,
    int? QuantityInStock);
