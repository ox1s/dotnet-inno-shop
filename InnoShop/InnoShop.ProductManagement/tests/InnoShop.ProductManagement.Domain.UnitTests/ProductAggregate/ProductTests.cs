using FluentAssertions;
using InnoShop.ProductManagement.Domain.ProductAggregate;

namespace InnoShop.ProductManagement.Domain.UnitTests.ProductAggregate;

public class ProductTests
{
    private static readonly Specs Iphone13 =
        new("iPhone 13", new StorageCapacity(128), "Midnight", ConditionGrade.Excellent, new BatteryHealth(91));

    private static readonly Specs Iphone13Worn =
        new("iPhone 13", new StorageCapacity(128), "Midnight", ConditionGrade.Fair, new BatteryHealth(84));

    [Fact]
    public void CreateProduct_ShouldKeepSpecs()
    {
        var product = Product.CreateProduct(Guid.NewGuid(), "iPhone 13", "Like new", new Price(400m), Iphone13);

        product.Specs.Should().Be(Iphone13);
    }

    [Fact]
    public void Update_ShouldReplaceSpecs()
    {
        var product = Product.CreateProduct(Guid.NewGuid(), "iPhone 13", "Like new", new Price(400m), Iphone13);

        var result = product.Update("iPhone 13", "Visible scratches", new Price(320m), Iphone13Worn);

        result.IsError.Should().BeFalse();
        product.Specs.Should().Be(Iphone13Worn);
    }

    [Fact]
    public void Update_WhenTitleIsEmpty_ShouldKeepOldSpecs()
    {
        var product = Product.CreateProduct(Guid.NewGuid(), "iPhone 13", "Like new", new Price(400m), Iphone13);

        var result = product.Update(" ", "Visible scratches", new Price(320m), Iphone13Worn);

        result.FirstError.Should().Be(ProductErrors.InvalidTitle);
        product.Specs.Should().Be(Iphone13);
    }
}
