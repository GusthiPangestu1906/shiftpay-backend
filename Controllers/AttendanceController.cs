using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayrollApi.DTOs;
using PayrollApi.Services;

namespace PayrollApi.Controllers;

[ApiController]
[Authorize]
[Route("api/attendance")]
public class AttendanceController(AttendanceService service) : ControllerBase
{
    private bool CanManageAll => User.HasClaim("permission", "employees:manage");
    private int CurrentEmployeeId => int.Parse(User.FindFirstValue("employeeId") ?? "0");

    [HttpPost("clock-in")]
    public IActionResult ClockIn([FromBody] ClockInRequest req)
    {
        if (!User.HasClaim("permission", "attendance:manage")) return Forbid();
        var targetId = CanManageAll ? req.EmployeeId : CurrentEmployeeId;
        if (targetId <= 0) return BadRequest(new { message = "No employee profile linked to your account." });

        try { return Created("", service.ClockIn(req with { EmployeeId = targetId })); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPost("clock-out")]
    public IActionResult ClockOut([FromBody] ClockOutRequest req)
    {
        if (!User.HasClaim("permission", "attendance:manage")) return Forbid();
        var targetId = CanManageAll ? req.EmployeeId : CurrentEmployeeId;
        if (targetId <= 0) return BadRequest(new { message = "No employee profile linked to your account." });

        try { return Ok(service.ClockOut(req with { EmployeeId = targetId })); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpGet]
    public IActionResult List([FromQuery] int? employeeId, [FromQuery] string? startDate, [FromQuery] string? endDate)
    {
        var scopedId = CanManageAll ? employeeId : (CurrentEmployeeId > 0 ? CurrentEmployeeId : -1);
        return Ok(service.List(scopedId, startDate, endDate));
    }
}
