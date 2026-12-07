namespace InnoShop.ProductManagement.Contracts.Products;

/// <summary>Device specs as the client sends them; Condition is Excellent, Good or Fair.</summary>
public record SpecsRequest(
    string Model,
    int StorageGb,
    string Color,
    string Condition,
    int BatteryHealth);
