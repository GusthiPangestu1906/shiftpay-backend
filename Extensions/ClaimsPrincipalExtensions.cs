using System.Security.Claims;

namespace PayrollApi.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserId(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue("id"), out var id) ? id : 0;

    public static int GetEmployeeId(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue("employeeId"), out var id) ? id : 0;

    public static int GetRoleId(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue("roleId"), out var id) ? id : 0;

    public static bool HasPermission(this ClaimsPrincipal user, string permission) =>
        user.HasClaim("permission", permission);

    public static bool HasAnyPermission(this ClaimsPrincipal user, params string[] permissions) =>
        permissions.Any(p => user.HasClaim("permission", p));
}
