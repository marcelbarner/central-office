namespace CentralOffice.Domain.Finances.PensionInsurances;

public class PensionInsuranceAccountReportActivity: PensionInsuranceAccountActivity
{
    public decimal Balance { get; set; }
    public decimal? GuaranteedCapital { get; set; }
    public decimal? GuaranteedPension { get; set; }
}