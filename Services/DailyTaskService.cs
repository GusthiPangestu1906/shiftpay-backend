using PayrollApi.DTOs;
using PayrollApi.Models;
using PayrollApi.Repositories;

namespace PayrollApi.Services;

public record TaskCreator(int UserId, string Name, string Role);

public class DailyTaskService(DailyTaskRepository repo)
{
    private static readonly HashSet<string> ValidStatuses = ["Todo", "In Progress", "Done"];

    public List<DailyTask> List(int? employeeId, string? date, string? startDate, string? endDate)
    {
        var start = !string.IsNullOrWhiteSpace(date) ? date : startDate;
        var end = !string.IsNullOrWhiteSpace(date) ? date : endDate;
        return repo.Query(employeeId, start, end);
    }

    public DailyTask Create(int employeeId, TaskCreator creator, CreateDailyTaskRequest req)
    {
        if (employeeId <= 0)
            throw new ArgumentException("No employee profile linked to assign this task.");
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
            Status = status,
            CreatedByUserId = creator.UserId,
            CreatedByName = creator.Name,
            CreatedByRole = creator.Role
        });
    }

    public List<DailyTask> CreateBulk(int employeeId, TaskCreator creator, CreateBulkDailyTasksRequest req)
    {
        if (employeeId <= 0)
            throw new ArgumentException("No employee profile linked to assign this task.");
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
            Status = "Todo",
            CreatedByUserId = creator.UserId,
            CreatedByName = creator.Name,
            CreatedByRole = creator.Role
        }).ToList();

        return repo.CreateRange(tasks);
    }

    public DailyTask Update(int id, int currentEmployeeId, int currentUserId, UpdateDailyTaskRequest req)
    {
        var task = repo.FindById(id) ?? throw new KeyNotFoundException("Task not found.");
        if (currentEmployeeId <= 0 || task.EmployeeId != currentEmployeeId)
            throw new UnauthorizedAccessException("Only the assigned employee can update their backlog.");

        var isSelfCreated = task.CreatedByUserId == 0 || task.CreatedByUserId == currentUserId;
        if (isSelfCreated)
        {
            if (!string.IsNullOrWhiteSpace(req.ProjectName))
                task.ProjectName = req.ProjectName.Trim();
            if (!string.IsNullOrWhiteSpace(req.Title))
                task.Title = req.Title.Trim();
        }

        if (!string.IsNullOrWhiteSpace(req.Status))
        {
            var status = req.Status.Trim();
            if (!ValidStatuses.Contains(status))
                throw new ArgumentException("Status must be Todo, In Progress, or Done.");
            task.Status = status;
        }

        return repo.Update(task);
    }

    public void Delete(int id, int currentEmployeeId, int currentUserId)
    {
        var task = repo.FindById(id) ?? throw new KeyNotFoundException("Task not found.");
        if (currentEmployeeId <= 0 || task.EmployeeId != currentEmployeeId)
            throw new UnauthorizedAccessException("Only the assigned employee can delete their own backlog.");

        if (task.CreatedByUserId > 0 && task.CreatedByUserId != currentUserId)
            throw new UnauthorizedAccessException("Assigned backlog tasks cannot be deleted.");

        repo.Remove(id);
    }
}
