using PayrollApi.DTOs;
using PayrollApi.Models;
using PayrollApi.Repositories;

namespace PayrollApi.Services;

public class AttendanceService(AttendanceRepository repo)
{
    public WorkLog ClockIn(ClockInRequest req)
    {
        if (repo.FindOpenByEmployee(req.EmployeeId) is not null)
            throw new InvalidOperationException("Employee already clocked in.");

        return repo.Create(new WorkLog
        {
            EmployeeId = req.EmployeeId,
            Date = req.Date ?? DateTime.UtcNow.ToString("yyyy-MM-dd"),
            ClockIn = DateTime.UtcNow
        });
    }

    public WorkLog ClockOut(ClockOutRequest req)
    {
        var log = repo.FindOpenByEmployee(req.EmployeeId)
            ?? throw new KeyNotFoundException("Active clock-in not found.");

        var now = DateTime.UtcNow;
        var totalHours = Math.Max(0m, (decimal)(now - log.ClockIn).TotalHours);
        log.ClockOut = now;
        log.RegularHours = Math.Round(Math.Min(totalHours, req.StandardHours), 2);
        log.OvertimeHours = Math.Round(Math.Max(0m, totalHours - req.StandardHours), 2);
        return repo.Update(log);
    }

    public List<WorkLog> List(int? employeeId, string? startDate, string? endDate) =>
        repo.Query(employeeId, startDate, endDate);
}
