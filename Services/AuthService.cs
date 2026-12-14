using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using PayrollApi.DTOs;
using PayrollApi.Models;
using PayrollApi.Repositories;

namespace PayrollApi.Services;

public class AuthService(
    UserRepository repo,
    RoleRepository roleRepo,
    EmployeeRepository employeeRepo,
    TotpService totpService,
    string jwtSecret)
{
    public object RegisterEmployeeAccount(RegisterRequest req)
    {
        var email = req.Email.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(req.Password))
            throw new ArgumentException("Email and password are required.");

        var employee = employeeRepo.FindByEmail(email)
            ?? throw new KeyNotFoundException("Email is not registered in the employee directory. Contact your admin first.");

        if (employee.UserId is not null || repo.FindByEmail(email) is not null)
            throw new InvalidOperationException("This employee account has already been activated.");

        var role = roleRepo.FindById(employee.RoleId) ?? roleRepo.FindAll().First();
        var secret = totpService.GenerateSecret();

        var user = repo.Create(new User
        {
            EmployeeId = employee.Id,
            Name = employee.Name,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            RoleId = role.Id,
            Role = role.Name,
            TotpSecret = secret,
            IsTotpEnabled = false
        });

        employee.UserId = user.Id;
        employeeRepo.Update(employee);

        return new
        {
            user = new { user.Id, user.EmployeeId, user.Name, user.Email, user.RoleId, user.Role, permissions = role.Permissions },
            totpSecret = secret,
            otpauthUri = totpService.BuildOtpAuthUri(email, secret)
        };
    }

    public object VerifyTotpSetup(VerifyTotpSetupRequest req)
    {
        var user = repo.FindByEmail(req.Email.Trim().ToLowerInvariant())
            ?? throw new KeyNotFoundException("User account not found.");

        if (string.IsNullOrEmpty(user.TotpSecret) || !totpService.VerifyCode(user.TotpSecret, req.Code))
            throw new UnauthorizedAccessException("Invalid 6-digit Authenticator code. Please check your app and try again.");

        user.IsTotpEnabled = true;
        repo.Update(user);
        return IssueAuthResponse(user);
    }

    public object SetupTotpForLoggedInUser(int userId)
    {
        var user = repo.FindById(userId) ?? throw new KeyNotFoundException("User not found.");
        if (string.IsNullOrEmpty(user.TotpSecret))
        {
            user.TotpSecret = totpService.GenerateSecret();
            repo.Update(user);
        }
        return new
        {
            totpSecret = user.TotpSecret,
            otpauthUri = totpService.BuildOtpAuthUri(user.Email, user.TotpSecret),
            isTotpEnabled = user.IsTotpEnabled
        };
    }

    public object Login(LoginRequest req)
    {
        var user = repo.FindByEmail(req.Email.Trim().ToLowerInvariant());
        if (user is null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        if (user.IsTotpEnabled)
        {
            if (string.IsNullOrWhiteSpace(req.TotpCode))
            {
                return new { requiresTotp = true, email = user.Email };
            }
            if (string.IsNullOrEmpty(user.TotpSecret) || !totpService.VerifyCode(user.TotpSecret, req.TotpCode))
            {
                throw new UnauthorizedAccessException("Invalid 6-digit Authenticator code.");
            }
        }

        return IssueAuthResponse(user);
    }

    private object IssueAuthResponse(User user)
    {
        var role = roleRepo.FindById(user.RoleId) ?? roleRepo.FindByName(user.Role);
        var permissions = role?.Permissions ?? [];

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new("id", user.Id.ToString()),
            new("employeeId", (user.EmployeeId ?? 0).ToString()),
            new("name", user.Name),
            new("roleId", user.RoleId.ToString()),
            new("isTotpEnabled", user.IsTotpEnabled.ToString().ToLowerInvariant()),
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
            requiresTotp = false,
            token = new JwtSecurityTokenHandler().WriteToken(token),
            user = new
            {
                user.Id,
                user.EmployeeId,
                user.Name,
                user.Email,
                user.RoleId,
                role = role?.Name ?? user.Role,
                isTotpEnabled = user.IsTotpEnabled,
                permissions
            }
        };
    }
}
