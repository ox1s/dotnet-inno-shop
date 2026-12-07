using FluentValidation;
using InnoShop.ProductManagement.Application.Products.Common;

namespace InnoShop.ProductManagement.Application.Products.Commands.CreateProduct;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.");

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithMessage("Price must be greater than 0.");

        RuleFor(x => x.ImageUrls)
            .NotNull()
            .WithMessage("ImageUrls cannot be null.");

        RuleFor(x => x.Specs)
            .NotNull()
            .SetValidator(new SpecsRequestValidator());
    }
}
