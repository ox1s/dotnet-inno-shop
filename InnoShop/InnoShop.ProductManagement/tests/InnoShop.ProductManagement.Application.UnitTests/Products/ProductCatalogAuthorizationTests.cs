using ErrorOr;
using FluentAssertions;
using InnoShop.ProductManagement.Application.Common.Interfaces;
using InnoShop.ProductManagement.Application.Common.Models;
using InnoShop.ProductManagement.Application.Products.Commands.CreateProduct;
using InnoShop.ProductManagement.Application.Products.Commands.DeleteProduct;
using InnoShop.ProductManagement.Application.Products.Commands.UpdateProduct;
using InnoShop.ProductManagement.Contracts.Products;
using InnoShop.ProductManagement.Domain.ProductAggregate;
using InnoShop.SharedKernel.Security.Roles;
using NSubstitute;

namespace InnoShop.ProductManagement.Application.UnitTests.Products;

public class ProductCatalogAuthorizationTests
{
    private readonly IProductsRepository _productsRepository = Substitute.For<IProductsRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ICurrentUserProvider _currentUserProvider = Substitute.For<ICurrentUserProvider>();
    private static readonly SpecsRequest Specs = new("iPhone 14", 128, "Starlight", "Good", 88);

    private readonly Product _existingProduct = Product.CreateProduct(
        Guid.NewGuid(),
        "iPhone 13",
        "Grade A",
        new Price(400m),
        new Specs("iPhone 13", new StorageCapacity(128), "Midnight", ConditionGrade.Excellent, new BatteryHealth(91)));

    public ProductCatalogAuthorizationTests()
    {
        _productsRepository
            .GetByIdAsync(_existingProduct.Id, Arg.Any<CancellationToken>(), Arg.Any<bool>())
            .Returns(_existingProduct);
    }

    private void SignInAs(params string[] roles) =>
        _currentUserProvider.GetCurrentUser().Returns(
            new CurrentUser(Guid.NewGuid(), "user@example.com", [], roles));

    [Fact]
    public async Task CreateProduct_WhenUserIsNotAdmin_ShouldReturnForbidden()
    {
        SignInAs(AppRoles.Registered, AppRoles.Verified);
        var handler = new CreateProductCommandHandler(_productsRepository, _unitOfWork, _currentUserProvider);

        var result = await handler.Handle(
            new CreateProductCommand("iPhone 14", "Grade B", 500m, [], Specs), default);

        result.FirstError.Type.Should().Be(ErrorType.Forbidden);
        await _productsRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task CreateProduct_WhenUserIsAdmin_ShouldCreateProduct()
    {
        SignInAs(AppRoles.Admin);
        var handler = new CreateProductCommandHandler(_productsRepository, _unitOfWork, _currentUserProvider);

        var result = await handler.Handle(
            new CreateProductCommand("iPhone 14", "Grade B", 500m, [], Specs), default);

        result.IsError.Should().BeFalse();
        await _productsRepository.ReceivedWithAnyArgs(1).AddAsync(default!, default);
    }

    [Fact]
    public async Task UpdateProduct_WhenUserIsNotAdmin_ShouldReturnForbidden()
    {
        SignInAs(AppRoles.Registered, AppRoles.Verified);
        var handler = new UpdateProductCommandHandler(_productsRepository, _unitOfWork, _currentUserProvider);

        var result = await handler.Handle(
            new UpdateProductCommand(_existingProduct.Id, "Changed", "Changed", 1m, Specs), default);

        result.FirstError.Type.Should().Be(ErrorType.Forbidden);
        _existingProduct.Title.Should().Be("iPhone 13");
    }

    [Fact]
    public async Task UpdateProduct_WhenUserIsAdmin_ShouldUpdateProduct()
    {
        SignInAs(AppRoles.Admin);
        var handler = new UpdateProductCommandHandler(_productsRepository, _unitOfWork, _currentUserProvider);

        var result = await handler.Handle(
            new UpdateProductCommand(_existingProduct.Id, "iPhone 13 Pro", "Grade A", 450m, Specs), default);

        result.IsError.Should().BeFalse();
        _existingProduct.Title.Should().Be("iPhone 13 Pro");
    }

    [Fact]
    public async Task DeleteProduct_WhenUserIsNotAdmin_ShouldReturnForbidden()
    {
        SignInAs(AppRoles.Registered, AppRoles.Verified);
        var handler = new DeleteProductCommandHandler(_productsRepository, _unitOfWork, _currentUserProvider);

        var result = await handler.Handle(new DeleteProductCommand(_existingProduct.Id), default);

        result.FirstError.Type.Should().Be(ErrorType.Forbidden);
        _existingProduct.IsActive.Should().BeTrue();
    }
}
