using Microsoft.AspNetCore.Mvc;
using CertVerify.BLL.DTOs;
using CertVerify.BLL.Services;
using CertVerify.Guard;

namespace CertVerify.Controllers;

[Route("api/user")]
[ApiController]
[SessionAuthorizer("Admin")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService) => _userService = userService;

    [HttpGet]
    public async Task<IActionResult> GetUsers() => Ok(await _userService.GetUsers());

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetUser(Guid id)
    {
        var user = await _userService.GetUserById(id);
        return user is null ? NotFound(new { message = "User was not found." }) : Ok(user);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserDto userDto)
    {
        var user = await _userService.CreateUser(userDto);
        return user is null
            ? Conflict(new { message = "A user with this email already exists." })
            : CreatedAtAction(nameof(GetUser), new { id = user.id }, user);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteUser(Guid id) =>
        await _userService.DeleteUser(id)
            ? NoContent()
            : NotFound(new { message = "User was not found." });
}
