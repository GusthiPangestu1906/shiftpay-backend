using PayrollApi.Data;
using PayrollApi.Models;

namespace PayrollApi.Repositories;

public class PayrollRepository(AppDbContext db)
{
    public List<PayrollRecord> FindAll() => db.PayrollRecords.OrderByDescending(p => p.Id).ToList();

    public List<PayrollRecord> FindByEmployee(int employeeId) =>
        db.PayrollRecords.Where(p => p.EmployeeId == employeeId).OrderByDescending(p => p.Id).ToList();

    public PayrollRecord? FindById(int id) => db.PayrollRecords.FirstOrDefault(p => p.Id == id);

    public PayrollRecord Create(PayrollRecord record)
    {
        db.PayrollRecords.Add(record);
        db.SaveChanges();
        return record;
    }

    public PayrollRecord Update(PayrollRecord record)
    {
        db.PayrollRecords.Update(record);
        db.SaveChanges();
        return record;
    }
}
