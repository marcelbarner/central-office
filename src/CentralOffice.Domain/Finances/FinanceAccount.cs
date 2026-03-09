using CentralOffice.Domain.Finances.Kpis;

namespace CentralOffice.Domain.Finances;

public abstract class FinanceAccount
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public decimal Balance { get; set; }
    public ICollection<FinanceKpi>? Kpis { get; set; }
}