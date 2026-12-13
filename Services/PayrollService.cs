using PayrollApi.DTOs;
using PayrollApi.Models;
using PayrollApi.Repositories;

namespace PayrollApi.Services;

public class PayrollService(PayrollRepository repo, FinanceService financeService)
{
    public List<PayrollRecord> List() => repo.FindAll();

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

        financeService.CreateTransaction(userId, new CreateTransactionRequest(
            Type: "expense",
            Category: "Payroll",
            Amount: payroll.NetSalary,
            Date: payroll.PaidAt.Value.ToString("yyyy-MM-dd"),
            Description: $"Salary payment for {payroll.EmployeeName} ({payroll.PeriodStart} - {payroll.PeriodEnd})"));

        return payroll;
    }
}
