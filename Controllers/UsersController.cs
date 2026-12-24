using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/users")]
public sealed class UsersController : ControllerBase
{
    private readonly IUserService _users;

    public UsersController(IUserService users) => _users = users;

    [HttpGet]
    public ActionResult<IReadOnlyList<User>> GetAll() => Ok(_users.GetAll());

    [HttpGet("{id:int}")]
    public ActionResult<User> GetById(int id)
    {
        var user = _users.GetById(id);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpPost]
    public ActionResult<User> Create([FromBody] UserInput input)
    {
        // [ApiController] automatically returns HTTP 400 for invalid annotations.
        if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Email))
            return BadRequest(new { error = "Name and email cannot be blank." });
        if (!_users.TryCreate(input, out var created))
            return Conflict(new { error = "This email address is already registered." });
        return CreatedAtAction(nameof(GetById), new { id = created!.Id }, created);
    }

    [HttpPut("{id:int}")]
    public ActionResult<User> Update(int id, [FromBody] UserInput input)
    {
        if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Email))
            return BadRequest(new { error = "Name and email cannot be blank." });
        if (_users.GetById(id) is null) return NotFound();
        if (!_users.TryUpdate(id, input, out var updated))
            return Conflict(new { error = "This email address is already registered." });
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id) => _users.Delete(id) ? NoContent() : NotFound();
}
