using InnoShop.UserManagement.Domain.UserAggregate;
using TestCommon.TestConstans;

namespace TestCommon.UserAggregate;

public static class UserFactory
{
    public static User CreateUser(
        Email? email = null,
        string? passwordHash = null)
    {
        return User.CreateUser(
            email ?? Constants.User.Email,
            passwordHash ?? Constants.User.PasswordHash
        );
    }
}
