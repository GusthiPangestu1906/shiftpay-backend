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

    private bool CanCreate =>
        User.HasClaim("permission", "attendance:manage") || CanManageAll;

    private int CurrentEmployeeId => int.Parse(User.FindFirstValue("employeeId") ?? "0");
    private int CurrentUserId => int.Parse(User.FindFirstValue("id") ?? "0");
    private string CurrentUserName => User.FindFirstValue("name") ?? "Unknown";
    private string CurrentUserRole => User.FindFirstValue(ClaimTypes.Role) ?? "Staff";

    private TaskCreator Creator => new(CurrentUserId, CurrentUserName, CurrentUserRole);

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
        if (!CanCreate) return Forbid();
        var targetId = CanManageAll && req.EmployeeId > 0 ? req.EmployeeId : CurrentEmployeeId;
        try { return Created("", service.Create(targetId, Creator, req)); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPost("bulk")]
    public IActionResult CreateBulk([FromBody] CreateBulkDailyTasksRequest req)
    {
        if (!CanCreate) return Forbid();
        var targetId = CanManageAll && req.EmployeeId > 0 ? req.EmployeeId : CurrentEmployeeId;
        try { return Created("", service.CreateBulk(targetId, Creator, req)); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPatch("{id:int}")]
    public IActionResult Update(int id, [FromBody] UpdateDailyTaskRequest req)
    {
        try { return Ok(service.Update(id, CurrentEmployeeId, CurrentUserId, req)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (UnauthorizedAccessException) { return Forbid(); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        try { service.Delete(id, CurrentEmployeeId, CurrentUserId); return NoContent(); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }
}
