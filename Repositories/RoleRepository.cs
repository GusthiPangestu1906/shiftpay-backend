using PayrollApi.Data;
using PayrollApi.Models;

namespace PayrollApi.Repositories;

public class RoleRepository(AppDbContext db)
{
    public static readonly string[] AllPermissions =
    [
        "dashboard:view",
        "employees:manage",
        "attendance:manage",
        "payroll:calculate",
        "payroll:pay",
        "finance:manage",
        "roles:manage"
    ];

    public List<RoleDefinition> FindAll() => db.Roles.OrderBy(r => r.Id).ToList();

    public RoleDefinition? FindById(int id) => db.Roles.FirstOrDefault(r => r.Id == id);

    public RoleDefinition? FindByName(string name)
    {
        var normalized = name.Trim().ToLowerInvariant();
        return db.Roles.FirstOrDefault(r => r.Name.ToLower() == normalized);
    }

    public RoleDefinition Create(RoleDefinition role)
    {
        db.Roles.Add(role);
        db.SaveChanges();
        return role;
    }

    public RoleDefinition Update(RoleDefinition role)
    {
        db.Roles.Update(role);
        db.SaveChanges();
        return role;
    }

    public bool Remove(int id)
    {
        var role = FindById(id);
        if (role is null) return false;
        db.Roles.Remove(role);
        db.SaveChanges();
        return true;
    }
}
