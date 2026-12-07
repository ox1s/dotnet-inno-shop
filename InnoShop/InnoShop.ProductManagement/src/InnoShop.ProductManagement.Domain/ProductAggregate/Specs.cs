using ErrorOr;

namespace InnoShop.ProductManagement.Domain.ProductAggregate;

public sealed record Specs(
    string Model, StorageCapacity Storage, string Color, ConditionGrade Condition, BatteryHealth BatteryHealth)
{
    public static ErrorOr<Specs> Create(string model, StorageCapacity storageCapacity, string color, ConditionGrade condition, BatteryHealth batteryHealth)
    {
        return new Specs(model, storageCapacity, color, condition, batteryHealth);
    }
}
