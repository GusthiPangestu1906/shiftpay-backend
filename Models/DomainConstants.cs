namespace PayrollApi.Models;

public static class PermissionKeys
{
    public const string EmployeesManage = "employees:manage";
    public const string AttendanceManage = "attendance:manage";
    public const string PayrollCalculate = "payroll:calculate";
    public const string PayrollPay = "payroll:pay";
    public const string FinanceManage = "finance:manage";
    public const string RolesManage = "roles:manage";
}

public static class CorrectionStatuses
{
    public const string Pending = "Pending";
    public const string Approved = "Approved";
    public const string Rejected = "Rejected";
}

public static class CorrectionTypes
{
    public const string MissedClockIn = "Missed Clock-In";
    public const string MissedClockOut = "Missed Clock-Out";
    public const string Both = "Both";

    public static readonly IReadOnlySet<string> All =
        new HashSet<string> { MissedClockIn, MissedClockOut, Both };
}

public static class PayrollStatuses
{
    public const string Draft = "Draft";
    public const string Paid = "Paid";
}

public static class TaskStatuses
{
    public const string Todo = "Todo";
    public const string InProgress = "In Progress";
    public const string Done = "Done";
}

public static class FinanceTypes
{
    public const string Income = "income";
    public const string Expense = "expense";
}
