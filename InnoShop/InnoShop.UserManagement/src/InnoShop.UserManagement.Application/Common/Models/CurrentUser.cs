namespace InnoShop.UserManagement.Application.Common.Models;

public record CurrentUser(
    Guid Id,
    string Email,
    IReadOnlyList<string> Permissions,
    IReadOnlyList<string> Roles);
