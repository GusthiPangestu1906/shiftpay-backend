using PayrollApi.DTOs;
using PayrollApi.Models;
using PayrollApi.Repositories;

namespace PayrollApi.Services;

public class PayrollService(
    PayrollRepository repo,
    AttendanceRepository attendanceRepo,
    DailyTaskRepository taskRepo,
    FinanceService financeService)
{
    public List<PayrollRecord> List() => repo.FindAll();

    public List<PayrollRecord> ListByEmployee(int employeeId) => repo.FindByEmployee(employeeId);

    public object GetWorkSummary(int employeeId, string? periodStart, string? periodEnd)
    {
        var logs = attendanceRepo.Query(employeeId, periodStart, periodEnd);
        var completed = logs.Where(l => l.ClockOut is not null).ToList();
        var openShifts = logs.Count(l => l.ClockOut is null);
        var regularHours = Math.Round(completed.Sum(l => l.RegularHours), 2);
        var overtimeHours = Math.Round(completed.Sum(l => l.OvertimeHours), 2);

        var tasks = taskRepo.Query(employeeId, periodStart, periodEnd);
        var completedTasks = tasks.Count(t => t.Status == "Done");

        return new
        {
            employeeId,
            periodStart = periodStart ?? string.Empty,
            periodEnd = periodEnd ?? string.Empty,
            completedShifts = completed.Count,
            openShifts,
            regularHours,
            overtimeHours,
            totalTasks = tasks.Count,
            completedTasks
        };
    }

    public PayrollRecord Calculate(CalculatePayrollRequest req)
    {
        var regularPay = req.RegularHours * req.HourlyRate;
        var overtimePay = req.OvertimeHours * req.OvertimeRate;
        var netSalary = Math.Max(0m, regularPay + overtimePay - req.Deductions);

        return repo.Create(new PayrollRecord
        {
            EmployeeId = req.EmployeeId,
            EmployeeName = req.EmployeeName ?? $"Employee #{req.EmployeeId}",
            PeriodStart = req.PeriodStart,
            PeriodEnd = req.PeriodEnd,
            RegularPay = regularPay,
            OvertimePay = overtimePay,
            Deductions = req.Deductions,
            NetSalary = netSalary
        });
    }

    public PayrollRecord MarkAsPaid(int id, int userId)
    {
        var payroll = repo.FindById(id) ?? throw new KeyNotFoundException("Payroll record not found.");
        if (payroll.Status == "Paid")
            throw new InvalidOperationException("Payroll already paid.");

        payroll.Status = "Paid";
        payroll.PaidAt = DateTime.UtcNow;
        repo.Update(payroll);

        financeService.CreateTransaction(userId, new CreateTransactionRequest(
            Type: "expense",
            Category: "Payroll",
            Amount: payroll.NetSalary,
            Date: payroll.PaidAt.Value.ToString("yyyy-MM-dd"),
            Description: $"Salary payment for {payroll.EmployeeName} ({payroll.PeriodStart} - {payroll.PeriodEnd})"));

        return payroll;
    }
}
