using Ardalis.SmartEnum;
using InnoShop.SharedKernel.Security.Permissions;

namespace InnoShop.UserManagement.Domain.UserAggregate;

public sealed class Permission
{
    public static readonly Permission UserRead = new(1, AppPermissions.User.Read);
    public static readonly Permission UserDelete = new(2, AppPermissions.User.Delete);

    private Permission(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public int Id { get; init; }

    public string Name { get; init; }


    public static IReadOnlyList<Permission> List =>
    [
        UserRead,
        UserDelete
    ];
}
