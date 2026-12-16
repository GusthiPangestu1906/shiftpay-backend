using PayrollApi.Data;
using PayrollApi.Models;

namespace PayrollApi.Repositories;

public class AttendanceCorrectionRepository(AppDbContext db)
{
    public List<AttendanceCorrection> Query(int? employeeId) =>
        db.AttendanceCorrections
            .Where(c => employeeId == null || c.EmployeeId == employeeId)
            .OrderByDescending(c => c.Id)
            .ToList();

    public AttendanceCorrection? FindById(int id) =>
        db.AttendanceCorrections.FirstOrDefault(c => c.Id == id);

    public int CountMonthlyForEmployee(int employeeId, string monthPrefix) =>
        db.AttendanceCorrections.Count(c =>
            c.EmployeeId == employeeId &&
            c.Status != "Rejected" &&
            c.Date.StartsWith(monthPrefix));

    public AttendanceCorrection Create(AttendanceCorrection correction)
    {
        db.AttendanceCorrections.Add(correction);
        db.SaveChanges();
        return correction;
    }

    public AttendanceCorrection Update(AttendanceCorrection correction)
    {
        db.AttendanceCorrections.Update(correction);
        db.SaveChanges();
        return correction;
    }
}
