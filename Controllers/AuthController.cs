using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayrollApi.DTOs;
using PayrollApi.Services;

namespace PayrollApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService service) : ControllerBase
{
    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest req)
    {
        try
        {
            var user = service.Register(req);
            return Created("", new { success = true, message = "User registered.", user });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { success = false, message = ex.Message });
        }
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest req)
    {
        try
        {
            var result = service.Login(req);
            return Ok(new { success = true, token = ((dynamic)result).token, user = ((dynamic)result).user });
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { success = false, message = ex.Message });
        }
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var user = new
        {
            id = int.Parse(User.FindFirstValue("id") ?? "0"),
            name = User.FindFirstValue("name") ?? "",
            email = User.FindFirstValue(ClaimTypes.Email) ?? "",
            roleId = int.Parse(User.FindFirstValue("roleId") ?? "0"),
            role = User.FindFirstValue(ClaimTypes.Role) ?? "",
            permissions = User.FindAll("permission").Select(c => c.Value).ToList()
        };
        return Ok(new { success = true, user });
    }
}
