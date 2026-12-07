using ErrorOr;
using InnoShop.ProductManagement.Application.Common.Interfaces;
using InnoShop.ProductManagement.Application.Products.Common;
using InnoShop.ProductManagement.Contracts.Products;
using MediatR;

namespace InnoShop.ProductManagement.Application.Products.Queries.ListProducts;

public class ListProductsQueryHandler(IProductsRepository productsRepository)
    : IRequestHandler<ListProductsQuery, ErrorOr<PagedProductResponse>>
{
    public async Task<ErrorOr<PagedProductResponse>> Handle(ListProductsQuery query, CancellationToken cancellationToken)
    {
        var (products, totalCount) = await productsRepository.GetPagedAsync(query.Page, query.PageSize, cancellationToken);

        var productResponses = products.Select(p => p.ToResponse()).ToList();

        var totalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize);

        return new PagedProductResponse(
            productResponses,
            query.Page,
            query.PageSize,
            totalCount,
            totalPages);
    }
}
