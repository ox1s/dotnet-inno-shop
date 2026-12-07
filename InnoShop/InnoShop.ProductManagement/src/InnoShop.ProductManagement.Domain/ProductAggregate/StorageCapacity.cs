using ErrorOr;

namespace InnoShop.ProductManagement.Domain.ProductAggregate;

public sealed record StorageCapacity(int Capacity)
{
    public static ErrorOr<StorageCapacity> Create(int capacity)
    {
        if (capacity <= 0)
        {
            return StorageCapacityErrors.InvalidCapacity;
        }

        return new StorageCapacity(capacity);
    }
}
