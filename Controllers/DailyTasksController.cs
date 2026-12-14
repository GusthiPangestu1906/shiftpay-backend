using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayrollApi.DTOs;
using PayrollApi.Services;

namespace PayrollApi.Controllers;

[ApiController]
[Authorize]
[Route("api/tasks")]
public class DailyTasksController(DailyTaskService service) : ControllerBase
{
    private bool CanManageAll =>
        User.HasClaim("permission", "employees:manage") ||
        User.HasClaim("permission", "payroll:calculate");

    private bool CanEditOwn =>
        User.HasClaim("permission", "attendance:manage") || CanManageAll;

    private int CurrentEmployeeId => int.Parse(User.FindFirstValue("employeeId") ?? "0");

    [HttpGet]
    public IActionResult List(
        [FromQuery] int? employeeId,
        [FromQuery] string? date,
        [FromQuery] string? startDate,
        [FromQuery] string? endDate)
    {
        var scopedId = CanManageAll ? employeeId : (CurrentEmployeeId > 0 ? CurrentEmployeeId : -1);
        return Ok(service.List(scopedId, date, startDate, endDate));
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateDailyTaskRequest req)
    {
        if (!CanEditOwn) return Forbid();
        var targetId = CanManageAll && req.EmployeeId > 0 ? req.EmployeeId : CurrentEmployeeId;
        try { return Created("", service.Create(targetId, req)); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPost("bulk")]
    public IActionResult CreateBulk([FromBody] CreateBulkDailyTasksRequest req)
    {
        if (!CanEditOwn) return Forbid();
        var targetId = CanManageAll && req.EmployeeId > 0 ? req.EmployeeId : CurrentEmployeeId;
        try { return Created("", service.CreateBulk(targetId, req)); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPatch("{id:int}")]
    public IActionResult Update(int id, [FromBody] UpdateDailyTaskRequest req)
    {
        if (!CanEditOwn) return Forbid();
        int? scopedId = CanManageAll ? null : CurrentEmployeeId;
        try { return Ok(service.Update(id, scopedId, req)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (UnauthorizedAccessException) { return Forbid(); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!CanEditOwn) return Forbid();
        int? scopedId = CanManageAll ? null : CurrentEmployeeId;
        try { service.Delete(id, scopedId); return NoContent(); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }
}
