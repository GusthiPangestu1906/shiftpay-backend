using PayrollApi.DTOs;
using PayrollApi.Models;
using PayrollApi.Repositories;

namespace PayrollApi.Services;

public class FinanceService(FinanceRepository repo)
{
    public List<FinanceTarget> ListTargets(int userId) => repo.FindTargetsByUser(userId);

    public FinanceTarget CreateTarget(int userId, CreateTargetRequest req)
    {
        var today = DateTime.UtcNow.ToString("yyyy-MM-dd");
        return repo.CreateTarget(new FinanceTarget
        {
            UserId = userId,
            Title = req.Title,
            Type = req.Type,
            Amount = req.Amount,
            StartDate = req.StartDate ?? today,
            EndDate = req.EndDate ?? today,
            Description = req.Description
        });
    }

    public List<FinanceTransaction> ListTransactions(int userId) => repo.FindTransactionsByUser(userId);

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

    public object GetStats(int userId)
    {
        var tx = repo.FindTransactionsByUser(userId);
        var totalIncome = tx.Where(t => t.Type == "income").Sum(t => t.Amount);
        var totalExpense = tx.Where(t => t.Type == "expense").Sum(t => t.Amount);
        var payrollExpense = tx.Where(t => t.Type == "expense" && t.Category == "Payroll").Sum(t => t.Amount);
        return new { totalIncome, totalExpense, payrollExpense, balance = totalIncome - totalExpense };
    }
}
