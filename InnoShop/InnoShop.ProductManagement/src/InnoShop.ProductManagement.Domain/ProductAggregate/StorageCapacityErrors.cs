using ErrorOr;

namespace InnoShop.ProductManagement.Domain.ProductAggregate;

public static class StorageCapacityErrors
{
    public static readonly Error InvalidCapacity = Error.Validation(
        "StorageCapacity.InvalidCapacity",
        "Storage Capacity must be positive");
}
