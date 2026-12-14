using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayrollApi.DTOs;
using PayrollApi.Services;

namespace PayrollApi.Controllers;

[ApiController]
[Authorize]
[Route("api/roles")]
public class RolesController(RoleService service) : ControllerBase
{
    private bool HasPermission(string perm) => User.HasClaim("permission", perm);

    [HttpGet]
    public IActionResult List() => Ok(service.List());

    [HttpGet("permissions")]
    public IActionResult Permissions() => Ok(service.ListAvailablePermissions());

    [HttpPost]
    public IActionResult Create([FromBody] RoleRequest req)
    {
        if (!HasPermission("roles:manage")) return Forbid();
        try
        {
            var created = service.Create(req);
            return Created("", created);
        }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] RoleRequest req)
    {
        if (!HasPermission("roles:manage")) return Forbid();
        try { return Ok(service.Update(id, req)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!HasPermission("roles:manage")) return Forbid();
        try { service.Delete(id); return NoContent(); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }
}
