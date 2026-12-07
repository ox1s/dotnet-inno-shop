namespace InnoShop.ProductManagement.Contracts.Products;

public record SpecsResponse(
    string Model,
    int StorageGb,
    string Color,
    string Condition,
    int BatteryHealth);
