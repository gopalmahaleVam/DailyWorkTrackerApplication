using MediatR;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Users.Commands;
using MyApp.Application.Users.DTOs;
using MyApp.Application.Users.Queries;

namespace RestApi_CQRS.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// ✅ GetAllUsers – Fetch all users
    /// </summary>
    /// <remarks>Returns the complete list of users.</remarks>
    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        List<UserResponseDto>? users = await _mediator.Send(new GetAllUsersQuery());
        return Ok(users);
    }

    /// <summary>
    /// ✅ GetUserById – Fetch a user by ID
    /// </summary>
    /// <param name="id">User ID</param>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetUserById(int id)
    {
        var user = await _mediator.Send(new GetUserByIdQuery(id));

        if (user == null)
            return NotFound();

        return Ok(user);
    }

    /// <summary>
    /// ✅ CreateUser – Create a new user
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
    {
        var id = await _mediator.Send(new CreateUserCommand(dto));

        return CreatedAtAction(
            nameof(GetUserById),
            new { id },
            null
        );
    }

    /// <summary>
    /// ✅ UpdateUser – Update an existing user
    /// </summary>
    /// <param name="id">User ID</param>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateUser(int id, [FromBody] UpdateUserDto dto)
    {
        var updated = await _mediator.Send(new UpdateUserCommand(id, dto));

        if (!updated)
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// ✅ DeleteUser – Delete a user by ID
    /// </summary>
    /// <param name="id">User ID</param>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var deleted = await _mediator.Send(new DeleteUserCommand(id));

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
