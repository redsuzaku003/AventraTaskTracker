using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskTracker.Infrastructure.Identity;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController(UserManager<ApplicationUser> users) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetUsers(CancellationToken cancellationToken)
    {
        var usersList = await users.Users
        .Select(user => new
        {
            user.Id,
            user.UserName,
            user.Email,
            Name = user.DisplayName ?? user.UserName!
        })
        .ToListAsync(cancellationToken);

        return Ok(usersList);
    }
}