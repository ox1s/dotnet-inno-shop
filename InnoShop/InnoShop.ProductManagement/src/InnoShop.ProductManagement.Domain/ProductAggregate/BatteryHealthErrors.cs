using ErrorOr;

namespace InnoShop.ProductManagement.Domain.ProductAggregate;

public static class BatteryHealthErrors
{
    public static readonly Error InvalidBatteryHealth = Error.Validation(
        "BatteryHealth.InvalidBatteryHealth",
        "Battery health must be from 0 to 100");
}
