using InnoShop.UserManagement.Domain.UserAggregate;
using InnoShop.UserManagement.TestCommon.TestConstants;


namespace InnoShop.UserManagement.TestCommon.UserAggregate;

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
