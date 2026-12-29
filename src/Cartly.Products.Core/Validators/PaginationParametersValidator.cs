using Cartly.Products.Core.Common;
using FluentValidation;

namespace Cartly.Products.Core.Validators;

public class PaginationParametersValidator : AbstractValidator<PaginationParameters>
{
    public PaginationParametersValidator()
    {
        RuleFor(p => p.PageNumber)
            .GreaterThanOrEqualTo(1).WithMessage("Page number must be at least 1");

        RuleFor(p => p.PageSize)
            .InclusiveBetween(1, PaginationParameters.MaxPageSize)
            .WithMessage($"Page size must be between 1 and {PaginationParameters.MaxPageSize}");
    }
}
