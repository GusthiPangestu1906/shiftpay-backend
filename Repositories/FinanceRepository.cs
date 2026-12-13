using PayrollApi.Models;

namespace PayrollApi.Repositories;

public class FinanceRepository
{
    private readonly List<FinanceTarget> _targets = [];
    private readonly List<FinanceTransaction> _transactions = [];

    public List<FinanceTarget> FindTargetsByUser(int userId) =>
        _targets.Where(t => t.UserId == userId).ToList();

    public FinanceTarget CreateTarget(FinanceTarget target)
    {
        target.Id = _targets.Count + 1;
        _targets.Add(target);
        return target;
    }

    public List<FinanceTransaction> FindTransactionsByUser(int userId) =>
        _transactions.Where(tx => tx.UserId == userId).ToList();

    public FinanceTransaction CreateTransaction(FinanceTransaction tx)
    {
        tx.Id = _transactions.Count + 1;
        _transactions.Add(tx);
        return tx;
    }
}
