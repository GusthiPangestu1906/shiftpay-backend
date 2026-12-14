using PayrollApi.DTOs;
using PayrollApi.Models;
using PayrollApi.Repositories;

namespace PayrollApi.Services;

public class FinanceService(FinanceRepository repo, PayrollRepository payrollRepo)
{
    public List<FinanceTarget> ListTargets() => repo.FindAllTargets();

    public FinanceTarget CreateTarget(int userId, CreateTargetRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Title))
            throw new ArgumentException("Budget title is required.");
        if (req.Amount <= 0)
            throw new ArgumentException("Budget amount must be greater than zero.");

        var today = DateTime.UtcNow.ToString("yyyy-MM-dd");
        return repo.CreateTarget(new FinanceTarget
        {
            UserId = userId,
            Title = req.Title.Trim(),
            Type = string.IsNullOrWhiteSpace(req.Type) ? "payroll-budget" : req.Type.Trim(),
            Amount = req.Amount,
            StartDate = string.IsNullOrWhiteSpace(req.StartDate) ? today[..8] + "01" : req.StartDate,
            EndDate = string.IsNullOrWhiteSpace(req.EndDate) ? today : req.EndDate,
            Description = req.Description.Trim()
        });
    }

    public void DeleteTarget(int id)
    {
        if (!repo.RemoveTarget(id))
            throw new KeyNotFoundException("Budget target not found.");
    }

    public List<FinanceTransaction> ListTransactions() => repo.FindAllTransactions();

    public FinanceTransaction CreateTransaction(int userId, CreateTransactionRequest req) =>
        repo.CreateTransaction(new FinanceTransaction
        {
            UserId = userId,
            Type = req.Type,
            Category = req.Category,
            Amount = req.Amount,
            Date = req.Date ?? DateTime.UtcNow.ToString("yyyy-MM-dd"),
            Description = req.Description
        });

    public object GetStats()
    {
        var tx = repo.FindAllTransactions();
        var totalIncome = tx.Where(t => t.Type == "income").Sum(t => t.Amount);
        var totalExpense = tx.Where(t => t.Type == "expense").Sum(t => t.Amount);
        var payrollExpense = tx.Where(t => t.Type == "expense" && t.Category == "Payroll").Sum(t => t.Amount);

        var payrolls = payrollRepo.FindAll();
        var totalDraftPayroll = payrolls.Where(p => p.Status == "Draft").Sum(p => p.NetSalary);
        var totalPaidPayroll = payrolls.Where(p => p.Status == "Paid").Sum(p => p.NetSalary);
        var committedPayroll = totalDraftPayroll + totalPaidPayroll;

        var activeTarget = repo.FindAllTargets().FirstOrDefault();
        var activeBudgetAmount = activeTarget?.Amount ?? 0m;
        var activeBudgetTitle = activeTarget?.Title ?? string.Empty;
        var budgetRemaining = activeBudgetAmount > 0 ? activeBudgetAmount - committedPayroll : 0m;
        var budgetUsedPercent = activeBudgetAmount > 0
            ? Math.Round((committedPayroll / activeBudgetAmount) * 100m, 1)
            : 0m;

        return new
        {
            totalIncome,
            totalExpense,
            payrollExpense,
            balance = totalIncome - totalExpense,
            totalDraftPayroll,
            totalPaidPayroll,
            committedPayroll,
            activeBudgetAmount,
            activeBudgetTitle,
            budgetRemaining,
            budgetUsedPercent
        };
    }
}
