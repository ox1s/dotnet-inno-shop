using ErrorOr;

namespace InnoShop.ProductManagement.Domain.ProductAggregate;

public sealed record BatteryHealth(int Percent)
{
    public static ErrorOr<BatteryHealth> Create(int percent)
    {
        if (percent is < 0 or > 100)
        {
            return BatteryHealthErrors.InvalidBatteryHealth;
        }

        return new BatteryHealth(percent);
    }
}
