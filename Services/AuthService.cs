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
    public RegisterResult RegisterEmployeeAccount(RegisterRequest req)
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

        return new RegisterResult(
            ToUserSummary(user, role.Name, role.Permissions),
            secret,
            totpService.BuildOtpAuthUri(email, secret));
    }

    public LoginResult VerifyTotpSetup(VerifyTotpSetupRequest req)
    {
        var user = repo.FindByEmail(req.Email.Trim().ToLowerInvariant())
            ?? throw new KeyNotFoundException("User account not found.");

        if (string.IsNullOrEmpty(user.TotpSecret) || !totpService.VerifyCode(user.TotpSecret, req.Code))
            throw new UnauthorizedAccessException("Invalid 6-digit Authenticator code. Please check your app and try again.");

        user.IsTotpEnabled = true;
        repo.Update(user);
        return IssueAuthResponse(user);
    }

    public TotpSetupResult SetupTotpForLoggedInUser(int userId)
    {
        var user = repo.FindById(userId) ?? throw new KeyNotFoundException("User not found.");
        if (string.IsNullOrEmpty(user.TotpSecret))
        {
            user.TotpSecret = totpService.GenerateSecret();
            repo.Update(user);
        }

        return new TotpSetupResult(
            user.TotpSecret,
            totpService.BuildOtpAuthUri(user.Email, user.TotpSecret),
            user.IsTotpEnabled);
    }

    public LoginResult Login(LoginRequest req)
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
                return new LoginResult(RequiresTotp: true, Email: user.Email);
            }
            if (string.IsNullOrEmpty(user.TotpSecret) || !totpService.VerifyCode(user.TotpSecret, req.TotpCode))
            {
                throw new UnauthorizedAccessException("Invalid 6-digit Authenticator code.");
            }
        }

        return IssueAuthResponse(user);
    }

    private LoginResult IssueAuthResponse(User user)
    {
        var role = roleRepo.FindById(user.RoleId) ?? roleRepo.FindByName(user.Role);
        var roleName = role?.Name ?? user.Role;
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
            new(ClaimTypes.Role, roleName)
        };
        foreach (var perm in permissions)
        {
            claims.Add(new Claim("permission", perm));
        }

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(24),
            signingCredentials: creds);

        return new LoginResult(
            RequiresTotp: false,
            Token: new JwtSecurityTokenHandler().WriteToken(token),
            User: ToUserSummary(user, roleName, permissions));
    }

    private static UserSummaryDto ToUserSummary(User user, string roleName, List<string> permissions) =>
        new(user.Id, user.EmployeeId, user.Name, user.Email, user.RoleId, roleName, user.IsTotpEnabled, permissions);
}
