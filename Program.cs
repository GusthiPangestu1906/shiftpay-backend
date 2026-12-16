using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PayrollApi.Data;
using PayrollApi.Repositories;
using PayrollApi.Services;

var builder = WebApplication.CreateBuilder(args);

const string DevJwtFallback = "change_this_secret_in_production_32chars_min";
var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET") ?? DevJwtFallback;
if (jwtSecret == DevJwtFallback)
{
    Console.WriteLine("[Security] Warning: Using fallback JWT_SECRET. Set JWT_SECRET in production.");
}
if (jwtSecret.Length < 32)
{
    jwtSecret = jwtSecret.PadRight(32, '_');
}

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? Environment.GetEnvironmentVariable("DATABASE_URL")
    ?? "Host=localhost;Port=5432;Database=shiftpay;Username=shiftpay;Password=shiftpay_secret";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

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

// Dependency Injection (PostgreSQL Repositories & Services)
builder.Services.AddScoped<RoleRepository>();
builder.Services.AddScoped<WorkScheduleRepository>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<EmployeeRepository>();
builder.Services.AddScoped<AttendanceRepository>();
builder.Services.AddScoped<AttendanceCorrectionRepository>();
builder.Services.AddScoped<PayrollRepository>();
builder.Services.AddScoped<FinanceRepository>();
builder.Services.AddScoped<DailyTaskRepository>();

builder.Services.AddSingleton<TotpService>();
builder.Services.AddScoped<RoleService>();
builder.Services.AddScoped<WorkScheduleService>();
builder.Services.AddScoped(sp => new AuthService(
    sp.GetRequiredService<UserRepository>(),
    sp.GetRequiredService<RoleRepository>(),
    sp.GetRequiredService<EmployeeRepository>(),
    sp.GetRequiredService<TotpService>(),
    jwtSecret));
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<AttendanceService>();
builder.Services.AddScoped<FinanceService>();
builder.Services.AddScoped<PayrollService>();
builder.Services.AddScoped<DailyTaskService>();

var app = builder.Build();

InitializeDatabase(app);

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
    endpoints = new[] { "/health", "/api/auth", "/api/roles", "/api/schedules", "/api/employees", "/api/attendance", "/api/tasks", "/api/payroll", "/api/finance" }
}));

app.MapGet("/health", (AppDbContext db) => Results.Ok(new
{
    status = "ok",
    service = "be",
    runtime = "ASP.NET Core 8",
    database = db.Database.CanConnect() ? "postgresql" : "disconnected"
}));

app.MapControllers();

app.Run();

static void InitializeDatabase(WebApplication app)
{
    const int maxAttempts = 5;
    for (var attempt = 1; attempt <= maxAttempts; attempt++)
    {
        try
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            DbSeeder.Initialize(db);
            return;
        }
        catch (Exception ex) when (attempt < maxAttempts)
        {
            Console.WriteLine($"[DbSeeder] Waiting for PostgreSQL (attempt {attempt}/{maxAttempts}): {ex.Message}");
            Thread.Sleep(2000);
        }
    }
}
