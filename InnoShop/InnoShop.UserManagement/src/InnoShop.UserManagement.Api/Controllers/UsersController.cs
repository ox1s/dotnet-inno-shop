using InnoShop.UserManagement.Application.Users.Queries.GetUser;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoShop.UserManagement.Api.Controllers;

[Route("api/v1/users")]
public class UsersController(ISender sender) : ApiController
{
    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> GetUser(Guid userId)
    {
        var query = new GetUserQuery(userId);
        var result = await sender.Send(query);

        return result.Match(
            user => Ok(user),
            Problem);
    }
}
