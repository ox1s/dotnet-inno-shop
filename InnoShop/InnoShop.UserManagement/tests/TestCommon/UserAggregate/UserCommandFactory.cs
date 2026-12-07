using InnoShop.UserManagement.Application.Authentication.Commands.ForgotPassword;
using InnoShop.UserManagement.Application.Authentication.Commands.Register;
using InnoShop.UserManagement.TestCommon.TestConstants;

namespace InnoShop.UserManagement.TestCommon.UserAggregate;

public static class UserCommandFactory
{
    public static RegisterCommand CreateCreateUserCommand(
        string? email = null,
        string? password = null)
    {
        return new RegisterCommand(
            Email: email ?? Constants.User.Email.Value,
            Password: password ?? Constants.User.PasswordHash);
    }
    public static ForgotPasswordCommand CreateForgotPasswordCommand(
        string? email = null)
    {
        return new ForgotPasswordCommand(
            Email: email ?? Constants.User.Email.Value
        );
    }
}
