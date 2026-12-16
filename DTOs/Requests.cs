namespace PayrollApi.DTOs;

public record RegisterRequest(string Email, string Password);
public record VerifyTotpSetupRequest(string Email, string Code);
public record LoginRequest(string Email, string Password, string? TotpCode = null);

public record RoleRequest(
    string Name,
    string Description,
    List<string> Permissions,
    decimal MinHourlyRate,
    decimal DefaultHourlyRate,
    decimal MaxHourlyRate,
    decimal OvertimeRate,
    decimal DailyWorkHours = 8m,
    int? DefaultScheduleId = null);

public record EmployeeRequest(
    int RoleId,
    string Name,
    string Email,
    string? Position = null,
    decimal? HourlyRate = null,
    decimal? OvertimeRate = null,
    decimal? DailyWorkHours = null,
    int? CustomScheduleId = null);

public record WorkScheduleRequest(
    string Name,
    string WorkStartTime,
    string WorkEndTime,
    decimal DailyWorkHours = 8m,
    int BreakMinutes = 60,
    int GracePeriodMinutes = 15,
    string WorkDays = "Mon,Tue,Wed,Thu,Fri",
    bool IsFlexible = false);

public record ClockInRequest(int EmployeeId = 0, string? Date = null);
public record ClockOutRequest(int EmployeeId = 0, decimal StandardHours = 8m);

public record CreateAttendanceCorrectionRequest(
    string Date,
    string CorrectionType,
    string? RequestedClockInTime,
    string? RequestedClockOutTime,
    string Reason,
    int? WorkLogId = null);

public record ReviewCorrectionRequest(bool Approve, string ReviewNote = "");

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

public record CreateDailyTaskRequest(
    int EmployeeId,
    string ProjectName,
    string Title,
    string? Date = null,
    string? Status = null);

public record CreateBulkDailyTasksRequest(
    int EmployeeId,
    string ProjectName,
    List<string> Titles,
    string? Date = null);

public record UpdateDailyTaskRequest(
    string? ProjectName = null,
    string? Title = null,
    string? Status = null);
