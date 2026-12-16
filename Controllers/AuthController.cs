using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayrollApi.DTOs;
using PayrollApi.Extensions;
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
            var res = service.VerifyTotpSetup(req);
            return Ok(new { success = true, token = res.Token, user = res.User });
        }
        catch (KeyNotFoundException ex) { return NotFound(new { success = false, message = ex.Message }); }
        catch (UnauthorizedAccessException ex) { return Unauthorized(new { success = false, message = ex.Message }); }
    }

    [Authorize]
    [HttpGet("totp/setup")]
    public IActionResult SetupTotp()
    {
        var userId = User.GetUserId();
        return Ok(new { success = true, data = service.SetupTotpForLoggedInUser(userId) });
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest req)
    {
        try
        {
            var result = service.Login(req);
            if (result.RequiresTotp)
            {
                return Ok(new { success = true, requiresTotp = true, email = result.Email });
            }
            return Ok(new { success = true, requiresTotp = false, token = result.Token, user = result.User });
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
        var empIdRaw = User.GetEmployeeId();
        var user = new UserSummaryDto(
            Id: User.GetUserId(),
            EmployeeId: empIdRaw > 0 ? empIdRaw : null,
            Name: User.FindFirstValue("name") ?? string.Empty,
            Email: User.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
            RoleId: User.GetRoleId(),
            Role: User.FindFirstValue(ClaimTypes.Role) ?? string.Empty,
            IsTotpEnabled: User.FindFirstValue("isTotpEnabled") == "true",
            Permissions: User.FindAll("permission").Select(c => c.Value).ToList());
        return Ok(new { success = true, user });
    }
}
