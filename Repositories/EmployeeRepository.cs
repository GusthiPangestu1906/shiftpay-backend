using PayrollApi.Models;

namespace PayrollApi.Repositories;

public class EmployeeRepository
{
    private readonly List<Employee> _employees =
    [
        new Employee
        {
            Id = 1,
            RoleId = 3,
            UserId = 2,
            Name = "Demo Employee",
            Email = "pegawai@payroll.local",
            Position = "Staff",
            HourlyRate = 25000m,
            OvertimeRate = 37500m,
            DailyWorkHours = 8m
        }
    ];

    public List<Employee> FindAll() => _employees;
    public Employee? FindById(int id) => _employees.FirstOrDefault(e => e.Id == id);
    public Employee? FindByEmail(string email) =>
        _employees.FirstOrDefault(e => e.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

    public Employee Create(Employee employee)
    {
        employee.Id = _employees.Count == 0 ? 1 : _employees.Max(e => e.Id) + 1;
        _employees.Add(employee);
        return employee;
    }

    public bool Remove(int id)
    {
        var employee = FindById(id);
        return employee is not null && _employees.Remove(employee);
    }
}
