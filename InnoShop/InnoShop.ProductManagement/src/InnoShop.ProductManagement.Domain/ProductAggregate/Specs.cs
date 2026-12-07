using ErrorOr;

namespace InnoShop.ProductManagement.Domain.ProductAggregate;

public sealed record Specs(
    string Model,
    StorageCapacity Storage,
    string Color,
    ConditionGrade Condition,
    BatteryHealth BatteryHealth)
{
    public static ErrorOr<Specs> Create(
        string model,
        StorageCapacity storage,
        string color,
        ConditionGrade condition,
        BatteryHealth batteryHealth)
    {
        if (string.IsNullOrWhiteSpace(model))
        {
            return SpecsErrors.InvalidModel;
        }

        if (string.IsNullOrWhiteSpace(color))
        {
            return SpecsErrors.InvalidColor;
        }

        if (!Enum.IsDefined(condition))
        {
            return SpecsErrors.InvalidCondition;
        }

        return new Specs(model, storage, color, condition, batteryHealth);
    }
}
