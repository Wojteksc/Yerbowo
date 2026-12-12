namespace Yerbowo.Api.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class UsersController(IRequestDispatcher dispatcher) : ApiControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserDetailsDto>> GetUser(Guid id)
    {
        var user = await dispatcher.ExecuteQuery(new GetUserByIdQuery(id, UserId));

        if (user is null)
            return NotFound();

        return Ok(user);
    }

    [HttpGet("{email}")]
    public async Task<ActionResult<UserDetailsDto>> GetUser(string email)
    {
        var user = await dispatcher.ExecuteQuery(new GetUserByEmailQuery(email, UserId));

        if (user is null)
            return NotFound();

        return Ok(user);
    }

    [HttpPut("{id}")]
    [BadRequestFilter]
    public async Task<ActionResult> UpdateUser(Guid id, ChangeUserCommand user)
    {
        await dispatcher.ExecuteCommand(user with { RequestingUserId = UserId });

        return NoContent();
    }
}