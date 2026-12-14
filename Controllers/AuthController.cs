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
            var result = service.RegisterEmployeeAccount(req);
            return Created("", new { success = true, message = "Employee account created. Scan the QR code with your Authenticator app.", data = result });
        }
        catch (ArgumentException ex) { return BadRequest(new { success = false, message = ex.Message }); }
        catch (KeyNotFoundException ex) { return NotFound(new { success = false, message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { success = false, message = ex.Message }); }
    }

    [HttpPost("totp/verify-setup")]
    public IActionResult VerifyTotpSetup([FromBody] VerifyTotpSetupRequest req)
    {
        try
        {
            dynamic res = service.VerifyTotpSetup(req);
            return Ok(new { success = true, token = res.token, user = res.user });
        }
        catch (KeyNotFoundException ex) { return NotFound(new { success = false, message = ex.Message }); }
        catch (UnauthorizedAccessException ex) { return Unauthorized(new { success = false, message = ex.Message }); }
    }

    [Authorize]
    [HttpGet("totp/setup")]
    public IActionResult SetupTotp()
    {
        var userId = int.Parse(User.FindFirstValue("id") ?? "0");
        return Ok(new { success = true, data = service.SetupTotpForLoggedInUser(userId) });
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest req)
    {
        try
        {
            dynamic result = service.Login(req);
            if ((bool)result.requiresTotp)
            {
                return Ok(new { success = true, requiresTotp = true, email = result.email });
            }
            return Ok(new { success = true, requiresTotp = false, token = result.token, user = result.user });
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
        var empIdRaw = int.Parse(User.FindFirstValue("employeeId") ?? "0");
        var user = new
        {
            id = int.Parse(User.FindFirstValue("id") ?? "0"),
            employeeId = empIdRaw > 0 ? empIdRaw : (int?)null,
            name = User.FindFirstValue("name") ?? "",
            email = User.FindFirstValue(ClaimTypes.Email) ?? "",
            roleId = int.Parse(User.FindFirstValue("roleId") ?? "0"),
            role = User.FindFirstValue(ClaimTypes.Role) ?? "",
            isTotpEnabled = User.FindFirstValue("isTotpEnabled") == "true",
            permissions = User.FindAll("permission").Select(c => c.Value).ToList()
        };
        return Ok(new { success = true, user });
    }
}
