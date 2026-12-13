namespace PayrollApi.DTOs;

public record RegisterRequest(string Name, string Email, string Password, int? RoleId = null);
public record LoginRequest(string Email, string Password);

public record RoleRequest(
    string Name,
    string Description,
    List<string> Permissions,
    decimal MinHourlyRate,
    decimal DefaultHourlyRate,
    decimal MaxHourlyRate,
    decimal OvertimeRate,
    decimal DailyWorkHours = 8m);

public record EmployeeRequest(
    int RoleId,
    string Name,
    string? Position = null,
    decimal? HourlyRate = null,
    decimal? OvertimeRate = null,
    decimal? DailyWorkHours = null);

public record ClockInRequest(int EmployeeId, string? Date);
public record ClockOutRequest(int EmployeeId, decimal StandardHours = 8m);

public record CalculatePayrollRequest(
    int EmployeeId,
    string? EmployeeName,
    string PeriodStart,
    string PeriodEnd,
    decimal RegularHours = 0m,
    decimal OvertimeHours = 0m,
    decimal HourlyRate = 0m,
    decimal OvertimeRate = 0m,
    decimal Deductions = 0m);

public record CreateTargetRequest(string Title, string Type = "expense", decimal Amount = 0m, string? StartDate = null, string? EndDate = null, string Description = "");
public record CreateTransactionRequest(string Type, string Category, decimal Amount, string? Date = null, string Description = "");
