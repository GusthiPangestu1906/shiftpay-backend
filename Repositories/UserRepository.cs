using PayrollApi.Models;

namespace PayrollApi.Repositories;

public class UserRepository
{
    private readonly List<User> _users =
    [
        new User
        {
            Id = 1,
            EmployeeId = null,
            Name = "Admin Owner",
            Email = "admin@payroll.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            RoleId = 1,
            Role = "Admin Owner",
            IsTotpEnabled = false
        },
        new User
        {
            Id = 2,
            EmployeeId = 1,
            Name = "Demo Employee",
            Email = "pegawai@payroll.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("pegawai123"),
            RoleId = 3,
            Role = "Staff",
            IsTotpEnabled = false
        }
    ];

    public User? FindByEmail(string email) =>
        _users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

    public User? FindById(int id) => _users.FirstOrDefault(u => u.Id == id);

    public User Create(User user)
    {
        user.Id = _users.Count == 0 ? 1 : _users.Max(u => u.Id) + 1;
        _users.Add(user);
        return user;
    }
}
