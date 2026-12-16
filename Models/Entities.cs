namespace PayrollApi.Models;

public class RoleDefinition
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Permissions { get; set; } = [];
    public decimal MinHourlyRate { get; set; }
    public decimal DefaultHourlyRate { get; set; }
    public decimal MaxHourlyRate { get; set; }
    public decimal OvertimeRate { get; set; }
    public decimal DailyWorkHours { get; set; } = 8m;
    public int? DefaultScheduleId { get; set; }
    public bool IsSystem { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class User
{
    public int Id { get; set; }
    public int? EmployeeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int RoleId { get; set; }
    public string Role { get; set; } = "Staff";
    public string? TotpSecret { get; set; }
    public bool IsTotpEnabled { get; set; }
}

public class Employee
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public int? UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public decimal HourlyRate { get; set; }
    public decimal OvertimeRate { get; set; }
    public decimal DailyWorkHours { get; set; } = 8m;
    public int? CustomScheduleId { get; set; }
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class WorkSchedule
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string WorkStartTime { get; set; } = "09:00";
    public string WorkEndTime { get; set; } = "17:00";
    public decimal DailyWorkHours { get; set; } = 8m;
    public int BreakMinutes { get; set; } = 60;
    public int GracePeriodMinutes { get; set; } = 15;
    public string WorkDays { get; set; } = "Mon,Tue,Wed,Thu,Fri";
    public bool IsFlexible { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class WorkLog
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string Date { get; set; } = string.Empty;
    public DateTime ClockIn { get; set; }
    public DateTime? ClockOut { get; set; }
    public decimal RegularHours { get; set; }
    public decimal OvertimeHours { get; set; }
    public string ScheduleName { get; set; } = string.Empty;
    public bool IsLate { get; set; }
    public int LateMinutes { get; set; }
    public bool IsCorrected { get; set; }
    public string CorrectionReason { get; set; } = string.Empty;
    public int? CorrectedByUserId { get; set; }
}

public class AttendanceCorrection
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public int? WorkLogId { get; set; }
    public string Date { get; set; } = string.Empty;
    public string CorrectionType { get; set; } = "Missed Clock-Out";
    public DateTime? RequestedClockIn { get; set; }
    public DateTime? RequestedClockOut { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
    public int? ReviewedByUserId { get; set; }
    public string ReviewNote { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class PayrollRecord
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string PeriodStart { get; set; } = string.Empty;
    public string PeriodEnd { get; set; } = string.Empty;
    public decimal RegularPay { get; set; }
    public decimal OvertimePay { get; set; }
    public decimal Deductions { get; set; }
    public decimal NetSalary { get; set; }
    public string Status { get; set; } = "Draft";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }
}

public class FinanceTarget
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Type { get; set; } = "expense";
    public decimal Amount { get; set; }
    public string StartDate { get; set; } = string.Empty;
    public string EndDate { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class FinanceTransaction
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Date { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class DailyTask
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string Date { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = "Todo";
    public int CreatedByUserId { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public string CreatedByRole { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
