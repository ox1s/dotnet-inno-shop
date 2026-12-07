using FluentAssertions;
using InnoShop.ProductManagement.Domain.ProductAggregate;

namespace InnoShop.ProductManagement.Domain.UnitTests.ProductAggregate;

public class StorageCapacityTests
{
    [Theory]
    [InlineData(-2999)]
    [InlineData(-1)]
    public void Create_WhenCapacityIsOutsideSellableRange_ShouldReturnInvalidStorageCapacity(int value)
    {
        var result = StorageCapacity.Create(value);

        result.IsError.Should().BeTrue();
        result.FirstError.Should().Be(StorageCapacityErrors.InvalidCapacity);
    }

    [Theory]
    [InlineData(500)]
    [InlineData(1000)]
    public void Create_WhenCapacityIsInSellableRange_ShouldReturnStorageCapacity(int value)
    {
        var result = StorageCapacity.Create(value);

        result.IsError.Should().BeFalse();
        result.Value.Capacity.Should().Be(value);
    }
}
