using Cartly.Products.Core.DTOs;
using FluentValidation;

namespace Cartly.Products.Core.Validators;

public class ProductAddRequestValidator : AbstractValidator<ProductAddRequest>
{
    public ProductAddRequestValidator()
    {
        RuleFor(r => r.ProductName).ValidProductName();
        RuleFor(r => r.Category).ValidCategory();
        RuleFor(r => r.UnitPrice).ValidUnitPrice();
        RuleFor(r => r.QuantityInStock).ValidQuantityInStock();
    }
}
