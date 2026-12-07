using ErrorOr;
using InnoShop.ProductManagement.Application.Common.Interfaces;
using InnoShop.ProductManagement.Domain.ProductAggregate;
using InnoShop.SharedKernel.Security.Roles;
using MediatR;

namespace InnoShop.ProductManagement.Application.Products.Commands.DeleteProduct;

public class DeleteProductCommandHandler(
    IProductsRepository productsRepository,
    IUnitOfWork unitOfWork,
    ICurrentUserProvider currentUserProvider)
    : IRequestHandler<DeleteProductCommand, ErrorOr<Success>>
{
    public async Task<ErrorOr<Success>> Handle(DeleteProductCommand command, CancellationToken cancellationToken)
    {
        var product = await productsRepository.GetByIdAsync(command.Id, cancellationToken, ignoreQueryFilters: true);

        if (product is null)
        {
            return Error.NotFound("Product.NotFound", "Product not found.");
        }

        var currentUser = currentUserProvider.GetCurrentUser();

        if (!currentUser.Roles.Contains(AppRoles.Admin))
        {
            return ProductErrors.Forbidden;
        }

        // Soft delete
        product.Hide();

        await productsRepository.UpdateAsync(product, cancellationToken);
        await unitOfWork.CommitChangesAsync(cancellationToken);

        return Result.Success;
    }
}
