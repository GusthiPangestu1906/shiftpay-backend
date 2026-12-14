using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayrollApi.DTOs;
using PayrollApi.Services;

namespace PayrollApi.Controllers;

[ApiController]
[Authorize]
[Route("api/finance")]
public class FinanceController(FinanceService service) : ControllerBase
{
    private int CurrentUserId => int.Parse(User.FindFirstValue("id") ?? "0");
    private bool CanManageFinance => User.HasClaim("permission", "finance:manage");

    [HttpGet("targets")]
    public IActionResult ListTargets() => CanManageFinance ? Ok(service.ListTargets()) : Forbid();

    [HttpPost("targets")]
    public IActionResult CreateTarget([FromBody] CreateTargetRequest req)
    {
        if (!CanManageFinance) return Forbid();
        try { return Created("", service.CreateTarget(CurrentUserId, req)); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("targets/{id:int}")]
    public IActionResult DeleteTarget(int id)
    {
        if (!CanManageFinance) return Forbid();
        try { service.DeleteTarget(id); return NoContent(); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpGet("transactions")]
    public IActionResult ListTransactions() => CanManageFinance ? Ok(service.ListTransactions()) : Forbid();

    [HttpPost("transactions")]
    public IActionResult CreateTransaction([FromBody] CreateTransactionRequest req)
    {
        if (!CanManageFinance) return Forbid();
        return Created("", service.CreateTransaction(CurrentUserId, req));
    }

    [HttpGet("stats")]
    public IActionResult GetStats() => CanManageFinance ? Ok(service.GetStats()) : Forbid();
}
