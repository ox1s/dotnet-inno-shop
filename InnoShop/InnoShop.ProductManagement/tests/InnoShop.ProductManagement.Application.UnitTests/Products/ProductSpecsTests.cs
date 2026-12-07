using FluentAssertions;
using InnoShop.ProductManagement.Application.Common.Interfaces;
using InnoShop.ProductManagement.Application.Common.Models;
using InnoShop.ProductManagement.Application.Products.Commands.CreateProduct;
using InnoShop.ProductManagement.Application.Products.Commands.UpdateProduct;
using InnoShop.ProductManagement.Contracts.Products;
using InnoShop.ProductManagement.Domain.ProductAggregate;
using InnoShop.SharedKernel.Security.Roles;
using NSubstitute;

namespace InnoShop.ProductManagement.Application.UnitTests.Products;

public class ProductSpecsTests
{
    private static readonly SpecsRequest ValidSpecs = new("iPhone 13", 128, "Midnight", "excellent", 91);

    private readonly IProductsRepository _productsRepository = Substitute.For<IProductsRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ICurrentUserProvider _currentUserProvider = Substitute.For<ICurrentUserProvider>();

    public ProductSpecsTests()
    {
        _currentUserProvider.GetCurrentUser().Returns(
            new CurrentUser(Guid.NewGuid(), "admin@example.com", [], [AppRoles.Admin]));
    }

    private CreateProductCommandHandler CreateHandler() =>
        new(_productsRepository, _unitOfWork, _currentUserProvider);

    [Fact]
    public async Task CreateProduct_ShouldReturnSpecs()
    {
        var result = await CreateHandler().Handle(
            new CreateProductCommand("iPhone 13", "Like new", 400m, [], ValidSpecs), default);

        result.IsError.Should().BeFalse();
        result.Value.Specs.Should().Be(new SpecsResponse("iPhone 13", 128, "Midnight", "Excellent", 91));
    }

    [Theory]
    [InlineData("Mint")]
    [InlineData("1")]
    public async Task CreateProduct_WhenConditionIsUnknown_ShouldReturnInvalidCondition(string condition)
    {
        var result = await CreateHandler().Handle(
            new CreateProductCommand("iPhone 13", "Like new", 400m, [], ValidSpecs with { Condition = condition }),
            default);

        result.FirstError.Should().Be(SpecsErrors.InvalidCondition);
        await _productsRepository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Fact]
    public async Task CreateProduct_WhenStorageAndBatteryAreInvalid_ShouldReturnBothErrors()
    {
        var result = await CreateHandler().Handle(
            new CreateProductCommand(
                "iPhone 13", "Like new", 400m, [], ValidSpecs with { StorageGb = 0, BatteryHealth = 120 }),
            default);

        result.Errors.Should().BeEquivalentTo(
            [StorageCapacityErrors.InvalidCapacity, BatteryHealthErrors.InvalidBatteryHealth]);
    }

    [Fact]
    public async Task UpdateProduct_ShouldReplaceSpecs()
    {
        var product = Product.CreateProduct(
            Guid.NewGuid(),
            "iPhone 13",
            "Like new",
            new Price(400m),
            new Specs(
                "iPhone 13",
                new StorageCapacity(128),
                "Midnight",
                ConditionGrade.Excellent,
                new BatteryHealth(91)));
        _productsRepository.GetByIdAsync(product.Id, Arg.Any<CancellationToken>(), Arg.Any<bool>()).Returns(product);
        var handler = new UpdateProductCommandHandler(_productsRepository, _unitOfWork, _currentUserProvider);

        var result = await handler.Handle(
            new UpdateProductCommand(
                product.Id, "iPhone 13", "Scratched", 320m, ValidSpecs with { Condition = "Fair", BatteryHealth = 84 }),
            default);

        result.IsError.Should().BeFalse();
        product.Specs.Condition.Should().Be(ConditionGrade.Fair);
        product.Specs.BatteryHealth.Should().Be(new BatteryHealth(84));
    }

    [Fact]
    public void CreateValidator_WhenSpecsAreMissing_ShouldFail()
    {
        var result = new CreateProductCommandValidator().Validate(
            new CreateProductCommand("iPhone 13", "Like new", 400m, [], null!));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Specs");
    }

    [Fact]
    public void CreateValidator_WhenConditionIsUnknown_ShouldFail()
    {
        var result = new CreateProductCommandValidator().Validate(
            new CreateProductCommand("iPhone 13", "Like new", 400m, [], ValidSpecs with { Condition = "Mint" }));

        result.Errors.Should().ContainSingle(e => e.PropertyName == "Specs.Condition");
    }

    [Fact]
    public void UpdateValidator_WhenSpecsAreMissing_ShouldFail()
    {
        var result = new UpdateProductCommandValidator().Validate(
            new UpdateProductCommand(Guid.NewGuid(), "iPhone 13", "Like new", 400m, null!));

        result.Errors.Should().Contain(e => e.PropertyName == "Specs");
    }
}
