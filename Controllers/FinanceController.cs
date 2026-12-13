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

    [HttpGet("targets")]
    public IActionResult ListTargets() => Ok(service.ListTargets(CurrentUserId));

    [HttpPost("targets")]
    public IActionResult CreateTarget([FromBody] CreateTargetRequest req)
    {
        if (!User.HasClaim("permission", "finance:manage")) return Forbid();
        return Created("", service.CreateTarget(CurrentUserId, req));
    }

    [HttpGet("transactions")]
    public IActionResult ListTransactions() => Ok(service.ListTransactions(CurrentUserId));

    [HttpPost("transactions")]
    public IActionResult CreateTransaction([FromBody] CreateTransactionRequest req)
    {
        if (!User.HasClaim("permission", "finance:manage")) return Forbid();
        return Created("", service.CreateTransaction(CurrentUserId, req));
    }

    [HttpGet("stats")]
    public IActionResult GetStats() => Ok(service.GetStats(CurrentUserId));
}
