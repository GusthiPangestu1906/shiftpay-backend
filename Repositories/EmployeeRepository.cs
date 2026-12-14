using PayrollApi.Data;
using PayrollApi.Models;

namespace PayrollApi.Repositories;

public class EmployeeRepository(AppDbContext db)
{
    public List<Employee> FindAll() => db.Employees.OrderBy(e => e.Id).ToList();

    public Employee? FindById(int id) => db.Employees.FirstOrDefault(e => e.Id == id);

    public Employee? FindByEmail(string email)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return db.Employees.FirstOrDefault(e => e.Email.ToLower() == normalized);
    }

    public Employee Create(Employee employee)
    {
        db.Employees.Add(employee);
        db.SaveChanges();
        return employee;
    }

    public Employee Update(Employee employee)
    {
        db.Employees.Update(employee);
        db.SaveChanges();
        return employee;
    }

    public bool Remove(int id)
    {
        var employee = FindById(id);
        if (employee is null) return false;

        var linkedUsers = db.Users.Where(u => u.EmployeeId == id).ToList();
        if (linkedUsers.Count > 0)
        {
            db.Users.RemoveRange(linkedUsers);
        }

        db.Employees.Remove(employee);
        db.SaveChanges();
        return true;
    }
}
