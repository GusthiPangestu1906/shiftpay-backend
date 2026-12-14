using PayrollApi.Data;
using PayrollApi.Models;

namespace PayrollApi.Repositories;

public class FinanceRepository(AppDbContext db)
{
    public List<FinanceTarget> FindAllTargets() =>
        db.FinanceTargets.OrderByDescending(t => t.Id).ToList();

    public FinanceTarget? FindTargetById(int id) =>
        db.FinanceTargets.FirstOrDefault(t => t.Id == id);

    public FinanceTarget CreateTarget(FinanceTarget target)
    {
        db.FinanceTargets.Add(target);
        db.SaveChanges();
        return target;
    }

    public bool RemoveTarget(int id)
    {
        var target = FindTargetById(id);
        if (target is null) return false;
        db.FinanceTargets.Remove(target);
        db.SaveChanges();
        return true;
    }

    public List<FinanceTransaction> FindAllTransactions() =>
        db.FinanceTransactions.OrderByDescending(tx => tx.Id).ToList();

    public FinanceTransaction CreateTransaction(FinanceTransaction tx)
    {
        db.FinanceTransactions.Add(tx);
        db.SaveChanges();
        return tx;
    }
}
