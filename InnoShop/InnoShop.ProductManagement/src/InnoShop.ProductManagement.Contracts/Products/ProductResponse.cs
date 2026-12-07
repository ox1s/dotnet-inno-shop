namespace InnoShop.ProductManagement.Contracts.Products;

public record ProductResponse(
    Guid Id,
    string Title,
    string Description,
    decimal Price,
    SpecsResponse Specs,
    List<string> ImageUrls,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    bool IsActive);
