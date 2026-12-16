using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayrollApi.DTOs;
using PayrollApi.Extensions;
using PayrollApi.Models;
using PayrollApi.Services;

namespace PayrollApi.Controllers;

[ApiController]
[Authorize]
[Route("api/employees")]
public class EmployeesController(EmployeeService service) : ControllerBase
{
    private bool CanViewDirectory =>
        User.HasAnyPermission(PermissionKeys.EmployeesManage, PermissionKeys.PayrollCalculate);

    [HttpGet]
    public IActionResult List()
    {
        if (CanViewDirectory) return Ok(service.List());
        var employeeId = User.GetEmployeeId();
        if (employeeId <= 0) return Ok(Array.Empty<object>());
        return Ok(service.List().Where(e => e.Id == employeeId).ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        if (!CanViewDirectory && id != User.GetEmployeeId()) return Forbid();
        try { return Ok(service.GetById(id)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpPost]
    public IActionResult Create([FromBody] EmployeeRequest req)
    {
        if (!User.HasPermission(PermissionKeys.EmployeesManage)) return Forbid();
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
        if (!User.HasPermission(PermissionKeys.EmployeesManage)) return Forbid();
        try { return Ok(service.Update(id, req)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!User.HasPermission(PermissionKeys.EmployeesManage)) return Forbid();
        try { service.Delete(id); return NoContent(); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }
}
