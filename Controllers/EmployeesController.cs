using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayrollApi.DTOs;
using PayrollApi.Services;

namespace PayrollApi.Controllers;

[ApiController]
[Authorize]
[Route("api/employees")]
public class EmployeesController(EmployeeService service) : ControllerBase
{
    private bool CanViewDirectory =>
        User.HasClaim("permission", "employees:manage") ||
        User.HasClaim("permission", "payroll:calculate");

    private int CurrentEmployeeId => int.Parse(User.FindFirstValue("employeeId") ?? "0");

    [HttpGet]
    public IActionResult List()
    {
        if (CanViewDirectory) return Ok(service.List());
        if (CurrentEmployeeId <= 0) return Ok(Array.Empty<object>());
        return Ok(service.List().Where(e => e.Id == CurrentEmployeeId).ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        if (!CanViewDirectory && id != CurrentEmployeeId) return Forbid();
        try { return Ok(service.GetById(id)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpPost]
    public IActionResult Create([FromBody] EmployeeRequest req)
    {
        if (!User.HasClaim("permission", "employees:manage")) return Forbid();
        try
        {
            var created = service.Create(req);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] EmployeeRequest req)
    {
        if (!User.HasClaim("permission", "employees:manage")) return Forbid();
        try { return Ok(service.Update(id, req)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!User.HasClaim("permission", "employees:manage")) return Forbid();
        try { service.Delete(id); return NoContent(); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }
}
