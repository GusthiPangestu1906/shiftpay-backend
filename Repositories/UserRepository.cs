using PayrollApi.Models;

namespace PayrollApi.Repositories;

public class UserRepository
{
    private readonly List<User> _users =
    [
        new User
        {
            Id = 1,
            Name = "Admin Owner",
            Email = "admin@payroll.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            RoleId = 1,
            Role = "Admin Owner"
        },
        new User
        {
            Id = 2,
            Name = "Demo Employee",
            Email = "pegawai@payroll.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("pegawai123"),
            RoleId = 3,
            Role = "Staff"
        }
    ];

    public User? FindByEmail(string email) =>
        _users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

    public User Create(User user)
    {
        user.Id = _users.Count + 1;
        _users.Add(user);
        return user;
    }
}
