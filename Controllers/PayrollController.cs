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
    [HttpGet]
    public IActionResult List() => Ok(service.List());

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
