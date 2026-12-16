using PayrollApi.Data;
using PayrollApi.Models;

namespace PayrollApi.Repositories;

public class WorkScheduleRepository(AppDbContext db)
{
    public List<WorkSchedule> FindAll() => db.WorkSchedules.OrderBy(s => s.Id).ToList();

    public WorkSchedule? FindById(int id) => db.WorkSchedules.FirstOrDefault(s => s.Id == id);

    public WorkSchedule? FindByName(string name)
    {
        var normalized = name.Trim().ToLowerInvariant();
        return db.WorkSchedules.FirstOrDefault(s => s.Name.ToLower() == normalized);
    }

    public WorkSchedule Create(WorkSchedule schedule)
    {
        db.WorkSchedules.Add(schedule);
        db.SaveChanges();
        return schedule;
    }

    public WorkSchedule Update(WorkSchedule schedule)
    {
        db.WorkSchedules.Update(schedule);
        db.SaveChanges();
        return schedule;
    }

    public bool Remove(int id)
    {
        var schedule = FindById(id);
        if (schedule is null) return false;
        db.WorkSchedules.Remove(schedule);
        db.SaveChanges();
        return true;
    }
}
