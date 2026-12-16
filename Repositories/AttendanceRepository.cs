using PayrollApi.Data;
using PayrollApi.Models;

namespace PayrollApi.Repositories;

public class AttendanceRepository(AppDbContext db)
{
    public WorkLog? FindById(int id) =>
        db.WorkLogs.FirstOrDefault(l => l.Id == id);

    public WorkLog? FindOpenByEmployee(int employeeId) =>
        db.WorkLogs.FirstOrDefault(l => l.EmployeeId == employeeId && l.ClockOut == null);

    public WorkLog Create(WorkLog log)
    {
        db.WorkLogs.Add(log);
        db.SaveChanges();
        return log;
    }

    public WorkLog Update(WorkLog log)
    {
        db.WorkLogs.Update(log);
        db.SaveChanges();
        return log;
    }

    public List<WorkLog> Query(int? employeeId, string? startDate, string? endDate) =>
        db.WorkLogs
            .Where(l =>
                (employeeId == null || l.EmployeeId == employeeId) &&
                (string.IsNullOrEmpty(startDate) || string.Compare(l.Date, startDate) >= 0) &&
                (string.IsNullOrEmpty(endDate) || string.Compare(l.Date, endDate) <= 0))
            .OrderByDescending(l => l.Id)
            .ToList();
}
