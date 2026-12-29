namespace Cartly.Products.Core.DTOs;

public record ProductResponse(
    Guid ProductID,
    string ProductName,
    string Category,
    double? UnitPrice,
    int? QuantityInStock);
