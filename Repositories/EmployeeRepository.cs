using PayrollApi.Models;

namespace PayrollApi.Repositories;

public class EmployeeRepository
{
    private readonly List<Employee> _employees = [];

    public List<Employee> FindAll() => _employees;
    public Employee? FindById(int id) => _employees.FirstOrDefault(e => e.Id == id);

    public Employee Create(Employee employee)
    {
        employee.Id = _employees.Count + 1;
        _employees.Add(employee);
        return employee;
    }

    public bool Remove(int id)
    {
        var employee = FindById(id);
        return employee is not null && _employees.Remove(employee);
    }
}
