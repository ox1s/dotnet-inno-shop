using ErrorOr;
using InnoShop.ProductManagement.Application.Common.Interfaces;
using InnoShop.ProductManagement.Application.Products.Common;
using InnoShop.ProductManagement.Contracts.Products;
using InnoShop.ProductManagement.Domain.ProductAggregate;
using InnoShop.SharedKernel.Security.Roles;
using MediatR;

namespace InnoShop.ProductManagement.Application.Products.Commands.UpdateProduct;

public class UpdateProductCommandHandler(
    IProductsRepository productsRepository,
    IUnitOfWork unitOfWork,
    ICurrentUserProvider currentUserProvider)
    : IRequestHandler<UpdateProductCommand, ErrorOr<ProductResponse>>
{
    public async Task<ErrorOr<ProductResponse>> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        if (!currentUserProvider.GetCurrentUser().Roles.Contains(AppRoles.Admin))
        {
            return ProductErrors.Forbidden;
        }

        var product = await productsRepository.GetByIdAsync(command.Id, cancellationToken);

        if (product is null)
        {
            return ProductErrors.NotFound;
        }

        var priceResult = Price.Create(command.Price);
        if (priceResult.IsError)
        {
            return priceResult.Errors;
        }

        var specsResult = command.Specs.ToSpecs();
        if (specsResult.IsError)
        {
            return specsResult.Errors;
        }

        var updateResult = product.Update(command.Title, command.Description, priceResult.Value, specsResult.Value);
        if (updateResult.IsError)
        {
            return updateResult.Errors;
        }

        await productsRepository.UpdateAsync(product, cancellationToken);
        await unitOfWork.CommitChangesAsync(cancellationToken);

        return product.ToResponse();
    }
}
