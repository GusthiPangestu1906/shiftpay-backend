using System.Globalization;
using PayrollApi.DTOs;
using PayrollApi.Models;
using PayrollApi.Repositories;

namespace PayrollApi.Services;

public class WorkScheduleService(
    WorkScheduleRepository repo,
    RoleRepository roleRepo,
    EmployeeRepository employeeRepo)
{
    public List<WorkSchedule> List() => repo.FindAll();

    public WorkSchedule GetById(int id) =>
        repo.FindById(id) ?? throw new KeyNotFoundException("Work schedule not found.");

    private static void Validate(WorkScheduleRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Name))
            throw new ArgumentException("Schedule name is required.");
        if (!TimeSpan.TryParseExact(req.WorkStartTime?.Trim(), "hh\\:mm", CultureInfo.InvariantCulture, out _))
            throw new ArgumentException("Work start time must use HH:mm format (e.g. 09:00).");
        if (!TimeSpan.TryParseExact(req.WorkEndTime?.Trim(), "hh\\:mm", CultureInfo.InvariantCulture, out _))
            throw new ArgumentException("Work end time must use HH:mm format (e.g. 17:00).");
        if (req.DailyWorkHours <= 0 || req.DailyWorkHours > 24)
            throw new ArgumentException("Daily work hours must be between 1 and 24.");
        if (req.BreakMinutes < 0 || req.BreakMinutes >= 480)
            throw new ArgumentException("Break minutes must be between 0 and 479.");
        if (req.GracePeriodMinutes < 0 || req.GracePeriodMinutes > 180)
            throw new ArgumentException("Grace period must be between 0 and 180 minutes.");
        if (string.IsNullOrWhiteSpace(req.WorkDays))
            throw new ArgumentException("At least one active work day is required.");
    }

    public WorkSchedule Create(WorkScheduleRequest req)
    {
        Validate(req);
        if (repo.FindByName(req.Name) is not null)
            throw new InvalidOperationException($"Schedule '{req.Name}' already exists.");

        return repo.Create(new WorkSchedule
        {
            Name = req.Name.Trim(),
            WorkStartTime = req.WorkStartTime.Trim(),
            WorkEndTime = req.WorkEndTime.Trim(),
            DailyWorkHours = req.DailyWorkHours,
            BreakMinutes = req.BreakMinutes,
            GracePeriodMinutes = req.GracePeriodMinutes,
            WorkDays = req.WorkDays.Trim(),
            IsFlexible = req.IsFlexible
        });
    }

    public WorkSchedule Update(int id, WorkScheduleRequest req)
    {
        Validate(req);
        var schedule = GetById(id);

        var existing = repo.FindByName(req.Name);
        if (existing is not null && existing.Id != id)
            throw new InvalidOperationException($"Schedule '{req.Name}' already exists.");

        schedule.Name = req.Name.Trim();
        schedule.WorkStartTime = req.WorkStartTime.Trim();
        schedule.WorkEndTime = req.WorkEndTime.Trim();
        schedule.DailyWorkHours = req.DailyWorkHours;
        schedule.BreakMinutes = req.BreakMinutes;
        schedule.GracePeriodMinutes = req.GracePeriodMinutes;
        schedule.WorkDays = req.WorkDays.Trim();
        schedule.IsFlexible = req.IsFlexible;
        return repo.Update(schedule);
    }

    public void Delete(int id)
    {
        _ = GetById(id);

        if (roleRepo.FindAll().Any(r => r.DefaultScheduleId == id))
            throw new InvalidOperationException("Schedule is still assigned as default to a Role. Reassign first.");
        if (employeeRepo.FindAll().Any(e => e.CustomScheduleId == id))
            throw new InvalidOperationException("Schedule is still assigned to an Employee. Reassign first.");

        repo.Remove(id);
    }
}
