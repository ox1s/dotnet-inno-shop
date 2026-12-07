using ErrorOr;
using InnoShop.ProductManagement.Application.Common.Interfaces;
using InnoShop.ProductManagement.Contracts.Products;
using InnoShop.ProductManagement.Domain.ProductAggregate;
using InnoShop.SharedKernel.Security.Roles;
using MediatR;

namespace InnoShop.ProductManagement.Application.Products.Commands.CreateProduct;

public class CreateProductCommandHandler(
    IProductsRepository productsRepository,
    IUnitOfWork unitOfWork,
    ICurrentUserProvider currentUserProvider)
    : IRequestHandler<CreateProductCommand, ErrorOr<ProductResponse>>
{
    public async Task<ErrorOr<ProductResponse>> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        if (!currentUserProvider.GetCurrentUser().Roles.Contains(AppRoles.Admin))
        {
            return ProductErrors.Forbidden;
        }

        var priceResult = Price.Create(command.Price);
        if (priceResult.IsError)
        {
            return priceResult.Errors;
        }

        var images = new List<Image>();
        foreach (var imageUrl in command.ImageUrls)
        {
            var imageResult = Image.Create(imageUrl);
            if (imageResult.IsError)
            {
                return imageResult.Errors;
            }

            images.Add(imageResult.Value);
        }

        var product = Product.CreateProduct(
            id: Guid.NewGuid(),
            title: command.Title,
            description: command.Description,
            price: priceResult.Value,
            images: images);

        await productsRepository.AddAsync(product, cancellationToken);
        await unitOfWork.CommitChangesAsync(cancellationToken);

        return new ProductResponse(
            product.Id,
            product.Title,
            product.Description,
            product.Price.Value,
            product.Images.Select(i => i.Url).ToList(),
            product.CreatedAt,
            product.UpdatedAt,
            product.IsActive);
    }
}
