namespace PayrollApi.DTOs;

public record UserSummaryDto(
    int Id,
    int? EmployeeId,
    string Name,
    string Email,
    int RoleId,
    string Role,
    bool IsTotpEnabled,
    List<string> Permissions);

public record RegisterResult(
    UserSummaryDto User,
    string TotpSecret,
    string OtpauthUri);

public record TotpSetupResult(
    string TotpSecret,
    string OtpauthUri,
    bool IsTotpEnabled);

public record LoginResult(
    bool RequiresTotp,
    string? Email = null,
    string? Token = null,
    UserSummaryDto? User = null);

public record WorkSummaryDto(
    int EmployeeId,
    string PeriodStart,
    string PeriodEnd,
    int CompletedShifts,
    int OpenShifts,
    decimal RegularHours,
    decimal OvertimeHours,
    int TotalTasks,
    int CompletedTasks);
