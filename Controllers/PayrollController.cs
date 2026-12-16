using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayrollApi.DTOs;
using PayrollApi.Extensions;
using PayrollApi.Models;
using PayrollApi.Services;

namespace PayrollApi.Controllers;

[ApiController]
[Authorize]
[Route("api/payroll")]
public class PayrollController(PayrollService service) : ControllerBase
{
    private bool CanViewAllPayrolls =>
        User.HasAnyPermission(PermissionKeys.PayrollCalculate, PermissionKeys.PayrollPay);

    [HttpGet]
    public IActionResult List()
    {
        if (CanViewAllPayrolls) return Ok(service.List());
        var employeeId = User.GetEmployeeId();
        return Ok(employeeId <= 0 ? Array.Empty<object>() : service.ListByEmployee(employeeId));
    }

    [HttpGet("work-summary")]
    public IActionResult WorkSummary([FromQuery] int employeeId, [FromQuery] string? periodStart, [FromQuery] string? periodEnd)
    {
        if (!User.HasPermission(PermissionKeys.PayrollCalculate)) return Forbid();
        if (employeeId <= 0) return BadRequest(new { message = "Valid employeeId is required." });
        return Ok(service.GetWorkSummary(employeeId, periodStart, periodEnd));
    }

    [HttpPost("calculate")]
    public IActionResult Calculate([FromBody] CalculatePayrollRequest req)
    {
        if (!User.HasPermission(PermissionKeys.PayrollCalculate)) return Forbid();
        try { return Created("", service.Calculate(req)); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPatch("{id:int}/pay")]
    public IActionResult Pay(int id)
    {
        if (!User.HasPermission(PermissionKeys.PayrollPay)) return Forbid();
        try
        {
            return Ok(service.MarkAsPaid(id, User.GetUserId()));
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }
}
