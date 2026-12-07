namespace InnoShop.ProductManagement.Domain.ProductAggregate;

/// <summary>Cosmetic condition of a refurbished device, best first.</summary>
public enum ConditionGrade
{
    /// <summary>Looks like new: no visible marks.</summary>
    Excellent,

    /// <summary>Light signs of use, visible up close.</summary>
    Good,

    /// <summary>Visible scratches or dents; works perfectly.</summary>
    Fair,
}
