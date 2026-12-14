using PayrollApi.Data;
using PayrollApi.Models;

namespace PayrollApi.Repositories;

public class DailyTaskRepository(AppDbContext db)
{
    public List<DailyTask> Query(int? employeeId, string? startDate, string? endDate) =>
        db.DailyTasks
            .Where(t =>
                (employeeId == null || t.EmployeeId == employeeId) &&
                (string.IsNullOrEmpty(startDate) || string.Compare(t.Date, startDate) >= 0) &&
                (string.IsNullOrEmpty(endDate) || string.Compare(t.Date, endDate) <= 0))
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .ToList();

    public DailyTask? FindById(int id) => db.DailyTasks.FirstOrDefault(t => t.Id == id);

    public DailyTask Create(DailyTask task)
    {
        db.DailyTasks.Add(task);
        db.SaveChanges();
        return task;
    }

    public List<DailyTask> CreateRange(List<DailyTask> tasks)
    {
        db.DailyTasks.AddRange(tasks);
        db.SaveChanges();
        return tasks;
    }

    public DailyTask Update(DailyTask task)
    {
        db.DailyTasks.Update(task);
        db.SaveChanges();
        return task;
    }

    public bool Remove(int id)
    {
        var task = FindById(id);
        if (task is null) return false;
        db.DailyTasks.Remove(task);
        db.SaveChanges();
        return true;
    }
}
