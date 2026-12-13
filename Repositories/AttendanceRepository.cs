using PayrollApi.Models;

namespace PayrollApi.Repositories;

public class AttendanceRepository
{
    private readonly List<WorkLog> _logs = [];

    public WorkLog? FindOpenByEmployee(int employeeId) =>
        _logs.FirstOrDefault(l => l.EmployeeId == employeeId && l.ClockOut is null);

    public WorkLog Create(WorkLog log)
    {
        log.Id = _logs.Count + 1;
        _logs.Add(log);
        return log;
    }

    public List<WorkLog> Query(int? employeeId, string? startDate, string? endDate) =>
        _logs.Where(l =>
            (employeeId is null || l.EmployeeId == employeeId) &&
            (string.IsNullOrEmpty(startDate) || string.CompareOrdinal(l.Date, startDate) >= 0) &&
            (string.IsNullOrEmpty(endDate) || string.CompareOrdinal(l.Date, endDate) <= 0)).ToList();
}
