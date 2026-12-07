using FluentValidation;
using InnoShop.ProductManagement.Contracts.Products;
using InnoShop.ProductManagement.Domain.ProductAggregate;

namespace InnoShop.ProductManagement.Application.Products.Common;

public class SpecsRequestValidator : AbstractValidator<SpecsRequest>
{
    public SpecsRequestValidator()
    {
        RuleFor(x => x.Model)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.StorageGb)
            .GreaterThan(0);

        RuleFor(x => x.Color)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.Condition)
            .IsEnumName(typeof(ConditionGrade), caseSensitive: false)
            .WithMessage("Condition must be Excellent, Good or Fair.");

        RuleFor(x => x.BatteryHealth)
            .InclusiveBetween(0, 100);
    }
}
