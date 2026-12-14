using PayrollApi.DTOs;
using PayrollApi.Models;
using PayrollApi.Repositories;

namespace PayrollApi.Services;

public class DailyTaskService(DailyTaskRepository repo)
{
    private static readonly HashSet<string> ValidStatuses = ["Todo", "In Progress", "Done"];

    public List<DailyTask> List(int? employeeId, string? date, string? startDate, string? endDate)
    {
        var start = !string.IsNullOrWhiteSpace(date) ? date : startDate;
        var end = !string.IsNullOrWhiteSpace(date) ? date : endDate;
        return repo.Query(employeeId, start, end);
    }

    public DailyTask Create(int employeeId, CreateDailyTaskRequest req)
    {
        if (employeeId <= 0)
            throw new ArgumentException("No employee profile linked to your account.");
        if (string.IsNullOrWhiteSpace(req.ProjectName) || string.IsNullOrWhiteSpace(req.Title))
            throw new ArgumentException("Project name and task title are required.");

        var status = string.IsNullOrWhiteSpace(req.Status) ? "Todo" : req.Status.Trim();
        if (!ValidStatuses.Contains(status))
            throw new ArgumentException("Status must be Todo, In Progress, or Done.");

        return repo.Create(new DailyTask
        {
            EmployeeId = employeeId,
            Date = string.IsNullOrWhiteSpace(req.Date) ? DateTime.UtcNow.ToString("yyyy-MM-dd") : req.Date.Trim(),
            ProjectName = req.ProjectName.Trim(),
            Title = req.Title.Trim(),
            Status = status
        });
    }

    public List<DailyTask> CreateBulk(int employeeId, CreateBulkDailyTasksRequest req)
    {
        if (employeeId <= 0)
            throw new ArgumentException("No employee profile linked to your account.");
        if (string.IsNullOrWhiteSpace(req.ProjectName))
            throw new ArgumentException("Project name is required.");

        var cleanedTitles = (req.Titles ?? [])
            .Select(t => t.Trim())
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .ToList();

        if (cleanedTitles.Count == 0)
            throw new ArgumentException("At least one task line is required.");

        var date = string.IsNullOrWhiteSpace(req.Date) ? DateTime.UtcNow.ToString("yyyy-MM-dd") : req.Date.Trim();
        var project = req.ProjectName.Trim();

        var tasks = cleanedTitles.Select(title => new DailyTask
        {
            EmployeeId = employeeId,
            Date = date,
            ProjectName = project,
            Title = title,
            Status = "Todo"
        }).ToList();

        return repo.CreateRange(tasks);
    }

    public DailyTask Update(int id, int? scopedEmployeeId, UpdateDailyTaskRequest req)
    {
        var task = repo.FindById(id) ?? throw new KeyNotFoundException("Task not found.");
        if (scopedEmployeeId is not null && task.EmployeeId != scopedEmployeeId.Value)
            throw new UnauthorizedAccessException("You can only modify your own tasks.");

        if (!string.IsNullOrWhiteSpace(req.ProjectName))
            task.ProjectName = req.ProjectName.Trim();
        if (!string.IsNullOrWhiteSpace(req.Title))
            task.Title = req.Title.Trim();
        if (!string.IsNullOrWhiteSpace(req.Status))
        {
            var status = req.Status.Trim();
            if (!ValidStatuses.Contains(status))
                throw new ArgumentException("Status must be Todo, In Progress, or Done.");
            task.Status = status;
        }

        return repo.Update(task);
    }

    public void Delete(int id, int? scopedEmployeeId)
    {
        var task = repo.FindById(id) ?? throw new KeyNotFoundException("Task not found.");
        if (scopedEmployeeId is not null && task.EmployeeId != scopedEmployeeId.Value)
            throw new UnauthorizedAccessException("You can only delete your own tasks.");

        repo.Remove(id);
    }
}
