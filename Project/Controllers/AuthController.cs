using Microsoft.AspNetCore.Mvc;
using CertVerify.BLL.DTOs;
using CertVerify.BLL.Services;

namespace CertVerify.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService) => _userService = userService;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var user = await _userService.Login(loginDto);
        if (user is null) return Unauthorized(new { message = "Email or password is incorrect." });

        HttpContext.Session.Clear();
        HttpContext.Session.SetString("user_id", user.id.ToString());
        HttpContext.Session.SetString("email", user.email);
        HttpContext.Session.SetString("role", user.role);
        return Ok(user);
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return Ok(new { message = "Logged out." });
    }

    [HttpGet("me")]
    public IActionResult Me()
    {
        var email = HttpContext.Session.GetString("email");
        if (string.IsNullOrWhiteSpace(email))
            return Unauthorized(new { message = "Login is required." });

        return Ok(new
        {
            id = HttpContext.Session.GetString("user_id"),
            email,
            role = HttpContext.Session.GetString("role")
        });
    }
}
