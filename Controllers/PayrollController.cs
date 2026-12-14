using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayrollApi.DTOs;
using PayrollApi.Services;

namespace PayrollApi.Controllers;

[ApiController]
[Authorize]
[Route("api/payroll")]
public class PayrollController(PayrollService service) : ControllerBase
{
    private bool CanViewAllPayrolls =>
        User.HasClaim("permission", "payroll:calculate") ||
        User.HasClaim("permission", "payroll:pay");

    private int CurrentEmployeeId => int.Parse(User.FindFirstValue("employeeId") ?? "0");

    [HttpGet]
    public IActionResult List()
    {
        if (CanViewAllPayrolls) return Ok(service.List());
        if (CurrentEmployeeId <= 0) return Ok(Array.Empty<object>());
        return Ok(service.ListByEmployee(CurrentEmployeeId));
    }

    [HttpGet("work-summary")]
    public IActionResult WorkSummary([FromQuery] int employeeId, [FromQuery] string? periodStart, [FromQuery] string? periodEnd)
    {
        if (!User.HasClaim("permission", "payroll:calculate")) return Forbid();
        if (employeeId <= 0) return BadRequest(new { message = "Valid employeeId is required." });
        return Ok(service.GetWorkSummary(employeeId, periodStart, periodEnd));
    }

    [HttpPost("calculate")]
    public IActionResult Calculate([FromBody] CalculatePayrollRequest req)
    {
        if (!User.HasClaim("permission", "payroll:calculate")) return Forbid();
        return Created("", service.Calculate(req));
    }

    [HttpPatch("{id:int}/pay")]
    public IActionResult Pay(int id)
    {
        if (!User.HasClaim("permission", "payroll:pay")) return Forbid();
        try
        {
            var userId = int.Parse(User.FindFirstValue("id") ?? "0");
            return Ok(service.MarkAsPaid(id, userId));
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }
}
