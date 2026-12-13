using PayrollApi.Models;

namespace PayrollApi.Repositories;

public class RoleRepository
{
    public static readonly string[] AllPermissions =
    [
        "dashboard:view",
        "employees:manage",
        "attendance:manage",
        "payroll:calculate",
        "payroll:pay",
        "finance:manage",
        "roles:manage"
    ];

    private readonly List<RoleDefinition> _roles =
    [
        new RoleDefinition
        {
            Id = 1,
            Name = "Admin Owner",
            Description = "Full system access including RBAC roles and salary bands.",
            Permissions = [..AllPermissions],
            MinHourlyRate = 50000m,
            DefaultHourlyRate = 75000m,
            MaxHourlyRate = 250000m,
            OvertimeRate = 112500m,
            DailyWorkHours = 8m,
            IsSystem = true
        },
        new RoleDefinition
        {
            Id = 2,
            Name = "HR & Payroll",
            Description = "Manages employees, attendance logs, and salary calculation.",
            Permissions = ["dashboard:view", "employees:manage", "attendance:manage", "payroll:calculate"],
            MinHourlyRate = 30000m,
            DefaultHourlyRate = 45000m,
            MaxHourlyRate = 90000m,
            OvertimeRate = 67500m,
            DailyWorkHours = 8m,
            IsSystem = false
        },
        new RoleDefinition
        {
            Id = 3,
            Name = "Staff",
            Description = "Operational staff with daily shift attendance access.",
            Permissions = ["dashboard:view", "attendance:manage"],
            MinHourlyRate = 18000m,
            DefaultHourlyRate = 25000m,
            MaxHourlyRate = 50000m,
            OvertimeRate = 37500m,
            DailyWorkHours = 8m,
            IsSystem = false
        }
    ];

    public List<RoleDefinition> FindAll() => _roles;
    public RoleDefinition? FindById(int id) => _roles.FirstOrDefault(r => r.Id == id);
    public RoleDefinition? FindByName(string name) =>
        _roles.FirstOrDefault(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    public RoleDefinition Create(RoleDefinition role)
    {
        role.Id = _roles.Count == 0 ? 1 : _roles.Max(r => r.Id) + 1;
        _roles.Add(role);
        return role;
    }

    public bool Remove(int id)
    {
        var role = FindById(id);
        return role is not null && _roles.Remove(role);
    }
}
