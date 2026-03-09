namespace CentralOffice.Domain.Finances.PensionInsurances;

public abstract class PensionInsuranceAccountActivity
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public int PensionInsuranceAccountId { get; set; }
    public PensionInsuranceAccount? PensionInsuranceAccount { get; set; }
}
