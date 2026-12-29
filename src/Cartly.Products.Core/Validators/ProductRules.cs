using FluentValidation;

namespace Cartly.Products.Core.Validators;

/// <summary>
/// Rules shared by the add and update validators, so the two can't drift apart.
/// Max lengths match the database columns.
/// </summary>
internal static class ProductRules
{
    public const int NameMaxLength = 100;
    public const int CategoryMaxLength = 100;

    public static IRuleBuilderOptions<T, string> ValidProductName<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithMessage("Product name is required")
            .MaximumLength(NameMaxLength).WithMessage($"Product name can't exceed {NameMaxLength} characters");

    public static IRuleBuilderOptions<T, string> ValidCategory<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty().WithMessage("Category is required")
            .MaximumLength(CategoryMaxLength).WithMessage($"Category can't exceed {CategoryMaxLength} characters");

    // Comparison validators skip null, so these only apply when a value is provided.
    public static IRuleBuilderOptions<T, double?> ValidUnitPrice<T>(this IRuleBuilder<T, double?> rule) =>
        rule.GreaterThanOrEqualTo(0).WithMessage("Unit price can't be negative");

    public static IRuleBuilderOptions<T, int?> ValidQuantityInStock<T>(this IRuleBuilder<T, int?> rule) =>
        rule.GreaterThanOrEqualTo(0).WithMessage("Quantity in stock can't be negative");
}
