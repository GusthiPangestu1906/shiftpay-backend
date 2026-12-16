using PayrollApi.DTOs;
using PayrollApi.Models;
using PayrollApi.Repositories;

namespace PayrollApi.Services;

public class RoleService(RoleRepository repo, EmployeeRepository employeeRepo)
{
    public List<RoleDefinition> List() => repo.FindAll();

    public string[] ListAvailablePermissions() => RoleRepository.AllPermissions;

    public RoleDefinition GetById(int id) =>
        repo.FindById(id) ?? throw new KeyNotFoundException("Role not found.");

    private static void ValidateSalaryBand(RoleRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Name))
            throw new ArgumentException("Role name is required.");
        if (req.MinHourlyRate < 0 || req.DefaultHourlyRate < 0 || req.MaxHourlyRate < 0 || req.OvertimeRate < 0)
            throw new ArgumentException("Rates cannot be negative.");
        if (req.MinHourlyRate > req.DefaultHourlyRate || req.DefaultHourlyRate > req.MaxHourlyRate)
            throw new ArgumentException("Salary band must satisfy: MinHourlyRate <= DefaultHourlyRate <= MaxHourlyRate.");
        if (req.DailyWorkHours <= 0 || req.DailyWorkHours > 24)
            throw new ArgumentException("Daily work hours must be between 1 and 24.");
    }

    public RoleDefinition Create(RoleRequest req)
    {
        ValidateSalaryBand(req);
        if (repo.FindByName(req.Name) is not null)
            throw new InvalidOperationException($"Role '{req.Name}' already exists.");

        var validPerms = req.Permissions.Where(p => RoleRepository.AllPermissions.Contains(p)).Distinct().ToList();
        return repo.Create(new RoleDefinition
        {
            Name = req.Name.Trim(),
            Description = req.Description.Trim(),
            Permissions = validPerms,
            MinHourlyRate = req.MinHourlyRate,
            DefaultHourlyRate = req.DefaultHourlyRate,
            MaxHourlyRate = req.MaxHourlyRate,
            OvertimeRate = req.OvertimeRate,
            DailyWorkHours = req.DailyWorkHours,
            DefaultScheduleId = req.DefaultScheduleId,
            IsSystem = false
        });
    }

    public RoleDefinition Update(int id, RoleRequest req)
    {
        ValidateSalaryBand(req);
        var role = GetById(id);

        var existing = repo.FindByName(req.Name);
        if (existing is not null && existing.Id != id)
            throw new InvalidOperationException($"Role '{req.Name}' already exists.");

        var validPerms = req.Permissions.Where(p => RoleRepository.AllPermissions.Contains(p)).Distinct().ToList();
        if (role.IsSystem && !validPerms.Contains("roles:manage"))
            validPerms.Add("roles:manage");

        role.Name = req.Name.Trim();
        role.Description = req.Description.Trim();
        role.Permissions = validPerms;
        role.MinHourlyRate = req.MinHourlyRate;
        role.DefaultHourlyRate = req.DefaultHourlyRate;
        role.MaxHourlyRate = req.MaxHourlyRate;
        role.OvertimeRate = req.OvertimeRate;
        role.DailyWorkHours = req.DailyWorkHours;
        role.DefaultScheduleId = req.DefaultScheduleId;
        return repo.Update(role);
    }

    public void Delete(int id)
    {
        var role = GetById(id);
        if (role.IsSystem)
            throw new InvalidOperationException("System role cannot be deleted.");

        var assignedCount = employeeRepo.FindAll().Count(e => e.RoleId == id);
        if (assignedCount > 0)
            throw new InvalidOperationException($"Role is still assigned to {assignedCount} employee(s). Reassign them first.");

        repo.Remove(id);
    }
}
