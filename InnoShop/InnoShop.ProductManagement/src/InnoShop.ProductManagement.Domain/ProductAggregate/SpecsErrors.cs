using ErrorOr;

namespace InnoShop.ProductManagement.Domain.ProductAggregate;

public static class SpecsErrors
{
    public static readonly Error InvalidModel = Error.Validation(
        "Specs.InvalidModel",
        "Model is required.");

    public static readonly Error InvalidColor = Error.Validation(
        "Specs.InvalidColor",
        "Color is required.");

    public static readonly Error InvalidCondition = Error.Validation(
        "Specs.InvalidCondition",
        "Condition must be Excellent, Good or Fair.");
}
