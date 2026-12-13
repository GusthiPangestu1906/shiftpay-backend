using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using PayrollApi.DTOs;
using PayrollApi.Models;
using PayrollApi.Repositories;

namespace PayrollApi.Services;

public class AuthService(UserRepository repo, RoleRepository roleRepo, string jwtSecret)
{
    public object Register(RegisterRequest req)
    {
        if (repo.FindByEmail(req.Email) is not null)
        {
            throw new InvalidOperationException("Email already registered.");
        }

        var role = (req.RoleId.HasValue ? roleRepo.FindById(req.RoleId.Value) : null)
                   ?? roleRepo.FindByName("Staff")
                   ?? roleRepo.FindAll().First();

        var user = repo.Create(new User
        {
            Name = req.Name,
            Email = req.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            RoleId = role.Id,
            Role = role.Name
        });

        return new { user.Id, user.Name, user.Email, user.RoleId, user.Role, permissions = role.Permissions };
    }

    public object Login(LoginRequest req)
    {
        var user = repo.FindByEmail(req.Email);
        if (user is null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var role = roleRepo.FindById(user.RoleId) ?? roleRepo.FindByName(user.Role);
        var permissions = role?.Permissions ?? [];

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new("id", user.Id.ToString()),
            new("name", user.Name),
            new("roleId", user.RoleId.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, role?.Name ?? user.Role)
        };
        foreach (var perm in permissions)
        {
            claims.Add(new Claim("permission", perm));
        }

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(24),
            signingCredentials: creds);

        return new
        {
            token = new JwtSecurityTokenHandler().WriteToken(token),
            user = new { user.Id, user.Name, user.Email, user.RoleId, role = role?.Name ?? user.Role, permissions }
        };
    }
}
