using Cartly.Products.Core.DTOs;
using FluentValidation;

namespace Cartly.Products.Core.Validators;

public class ProductUpdateRequestValidator : AbstractValidator<ProductUpdateRequest>
{
    public ProductUpdateRequestValidator()
    {
        RuleFor(r => r.ProductID).NotEmpty().WithMessage("Product ID is required");
        RuleFor(r => r.ProductName).ValidProductName();
        RuleFor(r => r.Category).ValidCategory();
        RuleFor(r => r.UnitPrice).ValidUnitPrice();
        RuleFor(r => r.QuantityInStock).ValidQuantityInStock();
    }
}
