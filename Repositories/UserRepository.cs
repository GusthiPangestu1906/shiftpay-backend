using PayrollApi.Data;
using PayrollApi.Models;

namespace PayrollApi.Repositories;

public class UserRepository(AppDbContext db)
{
    public User? FindByEmail(string email)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return db.Users.FirstOrDefault(u => u.Email.ToLower() == normalized);
    }

    public User? FindById(int id) => db.Users.FirstOrDefault(u => u.Id == id);

    public User Create(User user)
    {
        db.Users.Add(user);
        db.SaveChanges();
        return user;
    }

    public User Update(User user)
    {
        db.Users.Update(user);
        db.SaveChanges();
        return user;
    }
}
