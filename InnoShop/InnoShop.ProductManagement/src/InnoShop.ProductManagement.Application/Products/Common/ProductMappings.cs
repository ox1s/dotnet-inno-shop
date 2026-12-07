using ErrorOr;
using InnoShop.ProductManagement.Contracts.Products;
using InnoShop.ProductManagement.Domain.ProductAggregate;

namespace InnoShop.ProductManagement.Application.Products.Common;

public static class ProductMappings
{
    /// <summary>
    /// Builds the domain specs from the request; every invalid value is reported, not only the first.
    /// </summary>
    public static ErrorOr<Specs> ToSpecs(this SpecsRequest request)
    {
        var storage = StorageCapacity.Create(request.StorageGb);
        var batteryHealth = BatteryHealth.Create(request.BatteryHealth);
        var condition = ParseCondition(request.Condition);

        List<Error> errors =
        [
            .. storage.ErrorsOrEmptyList,
            .. batteryHealth.ErrorsOrEmptyList,
            .. condition.ErrorsOrEmptyList,
        ];

        if (errors.Count != 0)
        {
            return errors;
        }

        return Specs.Create(request.Model, storage.Value, request.Color, condition.Value, batteryHealth.Value);
    }

    public static ProductResponse ToResponse(this Product product) =>
        new(
            product.Id,
            product.Title,
            product.Description,
            product.Price.Value,
            new SpecsResponse(
                product.Specs.Model,
                product.Specs.Storage.Capacity,
                product.Specs.Color,
                product.Specs.Condition.ToString(),
                product.Specs.BatteryHealth.Percent),
            product.Images.Select(i => i.Url).ToList(),
            product.CreatedAt,
            product.UpdatedAt,
            product.IsActive);

    // Only the grade names are accepted: Enum.TryParse alone would also take numbers such as "1".
    private static ErrorOr<ConditionGrade> ParseCondition(string condition)
    {
        var name = Enum.GetNames<ConditionGrade>()
            .FirstOrDefault(n => n.Equals(condition, StringComparison.OrdinalIgnoreCase));

        if (name is null)
        {
            return SpecsErrors.InvalidCondition;
        }

        return Enum.Parse<ConditionGrade>(name);
    }
}
