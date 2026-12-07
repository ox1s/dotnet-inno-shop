using ErrorOr;

namespace InnoShop.UserManagement.Domain.UserAggregate;

public class UserErrors
{
    public static readonly Error UserNotFound = Error.NotFound(
        "User.UserNotFound",
        "User not found");
    public static readonly Error UserAlreadyActivated = Error.Conflict(
        "User.UserAlreadyActivated",
        "A User already activated");
    public static readonly Error UserAlreadyDeactivated = Error.Conflict(
        "User.UserAlreadyDseactivated",
        "The user is already deactivated");
    public static readonly Error NotFoundByEmail = Error.NotFound(
        "Users.NotFoundByEmail",
        "The user with the specified email was not found");

    public static readonly Error UserAlreadyExist = Error.Conflict(
        "Users.UserAlreadyExist",
        "User with this email already exist");
}
