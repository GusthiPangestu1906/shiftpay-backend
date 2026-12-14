using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using PayrollApi.Repositories;
using PayrollApi.Services;

var builder = WebApplication.CreateBuilder(args);

var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET") ?? "change_this_secret_in_production_32chars_min";
if (jwtSecret.Length < 32)
{
    jwtSecret = jwtSecret.PadRight(32, '_');
}

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ClockSkew = TimeSpan.Zero
        };
    });

// Dependency Injection (Repositories & Services)
builder.Services.AddSingleton<RoleRepository>();
builder.Services.AddSingleton<UserRepository>();
builder.Services.AddSingleton<EmployeeRepository>();
builder.Services.AddSingleton<AttendanceRepository>();
builder.Services.AddSingleton<PayrollRepository>();
builder.Services.AddSingleton<FinanceRepository>();

builder.Services.AddSingleton<TotpService>();
builder.Services.AddSingleton<RoleService>();
builder.Services.AddSingleton(sp => new AuthService(
    sp.GetRequiredService<UserRepository>(),
    sp.GetRequiredService<RoleRepository>(),
    sp.GetRequiredService<EmployeeRepository>(),
    sp.GetRequiredService<TotpService>(),
    jwtSecret));
builder.Services.AddSingleton<EmployeeService>();
builder.Services.AddSingleton<AttendanceService>();
builder.Services.AddSingleton<FinanceService>();
builder.Services.AddSingleton<PayrollService>();

var app = builder.Build();

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => Results.Ok(new
{
    service = "payroll-backend-aspnet8",
    status = "ok",
    swagger = "/swagger",
    endpoints = new[] { "/health", "/api/auth", "/api/roles", "/api/employees", "/api/attendance", "/api/payroll", "/api/finance" }
}));

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "be", runtime = "ASP.NET Core 8" }));

app.MapControllers();

app.Run();
