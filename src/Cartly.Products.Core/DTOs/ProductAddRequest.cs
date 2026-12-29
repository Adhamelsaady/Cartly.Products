namespace Cartly.Products.Core.DTOs;

public record ProductAddRequest(
    string ProductName,
    string Category,
    double? UnitPrice,
    int? QuantityInStock);
