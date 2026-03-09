namespace CentralOffice.Domain.Finances.Kpis;

public enum FinanceKpiType
{
    XIRR,
    TTWROR
}

public class FinanceKpi
{
    public int Id { get; set; }
    public FinanceKpiType Type { get; set; }
    public decimal Value { get; set; }
    public int FinanceAccountId { get; set; }
    public FinanceAccount? FinanceAccount { get; set; }
}