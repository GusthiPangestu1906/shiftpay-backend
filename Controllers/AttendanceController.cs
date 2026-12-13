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
    [HttpPost("clock-in")]
    public IActionResult ClockIn([FromBody] ClockInRequest req)
    {
        try { return Created("", service.ClockIn(req)); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPost("clock-out")]
    public IActionResult ClockOut([FromBody] ClockOutRequest req)
    {
        try { return Ok(service.ClockOut(req)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpGet]
    public IActionResult List([FromQuery] int? employeeId, [FromQuery] string? startDate, [FromQuery] string? endDate) =>
        Ok(service.List(employeeId, startDate, endDate));
}
