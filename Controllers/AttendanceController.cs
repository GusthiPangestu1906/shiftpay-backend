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
    private bool CanManageAll =>
        User.HasClaim("permission", "employees:manage") ||
        User.HasClaim("permission", "payroll:calculate");

    private int CurrentEmployeeId => int.Parse(User.FindFirstValue("employeeId") ?? "0");
    private int CurrentUserId => int.Parse(User.FindFirstValue("id") ?? "0");

    [HttpPost("clock-in")]
    public IActionResult ClockIn()
    {
        if (!User.HasClaim("permission", "attendance:manage")) return Forbid();
        if (CurrentEmployeeId <= 0)
            return BadRequest(new { message = "Strict Self-Only Attendance: only accounts linked to an employee profile can clock in." });

        try { return Created("", service.ClockIn(CurrentEmployeeId)); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPost("clock-out")]
    public IActionResult ClockOut()
    {
        if (!User.HasClaim("permission", "attendance:manage")) return Forbid();
        if (CurrentEmployeeId <= 0)
            return BadRequest(new { message = "Strict Self-Only Attendance: only accounts linked to an employee profile can clock out." });

        try { return Ok(service.ClockOut(CurrentEmployeeId)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpGet]
    public IActionResult List([FromQuery] int? employeeId, [FromQuery] string? startDate, [FromQuery] string? endDate)
    {
        var scopedId = CanManageAll ? employeeId : (CurrentEmployeeId > 0 ? CurrentEmployeeId : -1);
        return Ok(service.List(scopedId, startDate, endDate));
    }

    [HttpGet("corrections")]
    public IActionResult ListCorrections([FromQuery] int? employeeId)
    {
        var scopedId = CanManageAll ? employeeId : (CurrentEmployeeId > 0 ? CurrentEmployeeId : -1);
        return Ok(service.ListCorrections(scopedId));
    }

    [HttpPost("corrections")]
    public IActionResult RequestCorrection([FromBody] CreateAttendanceCorrectionRequest req)
    {
        if (!User.HasClaim("permission", "attendance:manage")) return Forbid();
        try { return Created("", service.RequestCorrection(CurrentEmployeeId, req)); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }

    [HttpPatch("corrections/{id:int}/review")]
    public IActionResult ReviewCorrection(int id, [FromBody] ReviewCorrectionRequest req)
    {
        if (!User.HasClaim("permission", "employees:manage")) return Forbid();
        try { return Ok(service.ReviewCorrection(id, CurrentUserId, CurrentEmployeeId, req)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }
}
