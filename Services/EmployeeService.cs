using PayrollApi.DTOs;
using PayrollApi.Models;
using PayrollApi.Repositories;

namespace PayrollApi.Services;

public class EmployeeService(EmployeeRepository repo, RoleRepository roleRepo)
{
    public List<Employee> List() => repo.FindAll();

    public Employee GetById(int id) =>
        repo.FindById(id) ?? throw new KeyNotFoundException("Employee not found.");

    private RoleDefinition ResolveAndValidateRole(EmployeeRequest req, out decimal hourlyRate, out decimal overtimeRate, out decimal dailyWorkHours)
    {
        var role = roleRepo.FindById(req.RoleId)
            ?? throw new KeyNotFoundException("Selected role not found in Master Data.");

        hourlyRate = req.HourlyRate ?? role.DefaultHourlyRate;
        if (hourlyRate < role.MinHourlyRate || hourlyRate > role.MaxHourlyRate)
        {
            throw new ArgumentException(
                $"Hourly rate (Rp {hourlyRate:N0}) must be within {role.Name}'s salary band: Rp {role.MinHourlyRate:N0} – Rp {role.MaxHourlyRate:N0}.");
        }

        overtimeRate = req.OvertimeRate ?? role.OvertimeRate;
        dailyWorkHours = req.DailyWorkHours ?? role.DailyWorkHours;
        return role;
    }

    public Employee Create(EmployeeRequest req)
    {
        var role = ResolveAndValidateRole(req, out var hourlyRate, out var overtimeRate, out var dailyHours);
        return repo.Create(new Employee
        {
            RoleId = role.Id,
            Name = req.Name.Trim(),
            Position = string.IsNullOrWhiteSpace(req.Position) ? role.Name : req.Position.Trim(),
            HourlyRate = hourlyRate,
            OvertimeRate = overtimeRate,
            DailyWorkHours = dailyHours
        });
    }

    public Employee Update(int id, EmployeeRequest req)
    {
        var employee = GetById(id);
        var role = ResolveAndValidateRole(req, out var hourlyRate, out var overtimeRate, out var dailyHours);

        employee.RoleId = role.Id;
        employee.Name = req.Name.Trim();
        employee.Position = string.IsNullOrWhiteSpace(req.Position) ? role.Name : req.Position.Trim();
        employee.HourlyRate = hourlyRate;
        employee.OvertimeRate = overtimeRate;
        employee.DailyWorkHours = dailyHours;
        return employee;
    }

    public void Delete(int id)
    {
        if (!repo.Remove(id))
            throw new KeyNotFoundException("Employee not found.");
    }
}
