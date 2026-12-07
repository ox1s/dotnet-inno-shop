using ErrorOr;
using InnoShop.ProductManagement.Application.Common.Interfaces;
using InnoShop.ProductManagement.Application.Products.Common;
using InnoShop.ProductManagement.Contracts.Products;
using InnoShop.ProductManagement.Domain.ProductAggregate;
using MediatR;

namespace InnoShop.ProductManagement.Application.Products.Queries.GetProduct;

public class GetProductQueryHandler(IProductsRepository productsRepository)
    : IRequestHandler<GetProductQuery, ErrorOr<ProductResponse>>
{
    public async Task<ErrorOr<ProductResponse>> Handle(GetProductQuery query, CancellationToken cancellationToken)
    {
        var product = await productsRepository.GetByIdAsync(query.Id, cancellationToken);

        if (product is null)
        {
            return ProductErrors.NotFound;
        }

        return product.ToResponse();
    }
}
