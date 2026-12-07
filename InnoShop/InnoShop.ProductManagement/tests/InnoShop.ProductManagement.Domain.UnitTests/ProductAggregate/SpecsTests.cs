using FluentAssertions;
using InnoShop.ProductManagement.Domain.ProductAggregate;

namespace InnoShop.ProductManagement.Domain.UnitTests.ProductAggregate;

public class SpecsTests
{
    private static readonly StorageCapacity Storage = new(128);
    private static readonly BatteryHealth Battery = new(90);

    [Fact]
    public void Create_WhenAllValuesAreValid_ShouldReturnSpecs()
    {
        var result = Specs.Create("iPhone 13", Storage, "Midnight", ConditionGrade.Excellent, Battery);

        result.IsError.Should().BeFalse();
        result.Value.Model.Should().Be("iPhone 13");
        result.Value.Storage.Should().Be(Storage);
        result.Value.Color.Should().Be("Midnight");
        result.Value.Condition.Should().Be(ConditionGrade.Excellent);
        result.Value.BatteryHealth.Should().Be(Battery);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WhenModelIsEmpty_ShouldReturnInvalidModel(string model)
    {
        var result = Specs.Create(model, Storage, "Midnight", ConditionGrade.Good, Battery);

        result.IsError.Should().BeTrue();
        result.FirstError.Should().Be(SpecsErrors.InvalidModel);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WhenColorIsEmpty_ShouldReturnInvalidColor(string color)
    {
        var result = Specs.Create("iPhone 13", Storage, color, ConditionGrade.Good, Battery);

        result.IsError.Should().BeTrue();
        result.FirstError.Should().Be(SpecsErrors.InvalidColor);
    }

    [Fact]
    public void Create_WhenConditionIsNotAKnownGrade_ShouldReturnInvalidCondition()
    {
        var result = Specs.Create("iPhone 13", Storage, "Midnight", (ConditionGrade)42, Battery);

        result.IsError.Should().BeTrue();
        result.FirstError.Should().Be(SpecsErrors.InvalidCondition);
    }
}
