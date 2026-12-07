using FluentAssertions;
using InnoShop.ProductManagement.Domain.ProductAggregate;

namespace InnoShop.ProductManagement.Domain.UnitTests.ProductAggregate;

public class BatteryHealthTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void Create_WhenPercentIsOutsideSellableRange_ShouldReturnInvalidBatteryHealth(int percent)
    {
        var result = BatteryHealth.Create(percent);

        result.IsError.Should().BeTrue();
        result.FirstError.Should().Be(BatteryHealthErrors.InvalidBatteryHealth);
    }

    [Theory]
    [InlineData(80)]
    [InlineData(100)]
    public void Create_WhenPercentIsInSellableRange_ShouldReturnBatteryHealth(int percent)
    {
        var result = BatteryHealth.Create(percent);

        result.IsError.Should().BeFalse();
        result.Value.Percent.Should().Be(percent);
    }
}
