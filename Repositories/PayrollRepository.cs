using PayrollApi.Models;

namespace PayrollApi.Repositories;

public class PayrollRepository
{
    private readonly List<PayrollRecord> _payrolls = [];

    public List<PayrollRecord> FindAll() => _payrolls;
    public PayrollRecord? FindById(int id) => _payrolls.FirstOrDefault(p => p.Id == id);

    public PayrollRecord Create(PayrollRecord record)
    {
        record.Id = _payrolls.Count + 1;
        _payrolls.Add(record);
        return record;
    }
}
