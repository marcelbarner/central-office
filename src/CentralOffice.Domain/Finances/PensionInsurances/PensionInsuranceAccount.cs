namespace CentralOffice.Domain.Finances.PensionInsurances;

public class PensionInsuranceAccount: FinanceAccount
{
    public decimal GuaranteedCapital { get; set; }
    public decimal GuaranteedPension { get; set; }
    public ICollection<PensionInsuranceAccountActivity>? Activity { get; set; }
}
