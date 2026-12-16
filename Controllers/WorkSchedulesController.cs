using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayrollApi.DTOs;
using PayrollApi.Services;

namespace PayrollApi.Controllers;

[ApiController]
[Authorize]
[Route("api/schedules")]
public class WorkSchedulesController(WorkScheduleService service) : ControllerBase
{
    private bool CanManageSchedules =>
        User.HasClaim("permission", "roles:manage") ||
        User.HasClaim("permission", "employees:manage");

    [HttpGet]
    public IActionResult List() => Ok(service.List());

    [HttpPost]
    public IActionResult Create([FromBody] WorkScheduleRequest req)
    {
        if (!CanManageSchedules) return Forbid();
        try { return Created("", service.Create(req)); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] WorkScheduleRequest req)
    {
        if (!CanManageSchedules) return Forbid();
        try { return Ok(service.Update(id, req)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!CanManageSchedules) return Forbid();
        try { service.Delete(id); return NoContent(); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }
}
