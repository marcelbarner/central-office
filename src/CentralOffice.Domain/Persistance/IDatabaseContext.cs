using CentralOffice.Domain.Finances.Kpis;
using CentralOffice.Domain.Finances.PensionInsurances;

using Microsoft.EntityFrameworkCore;

namespace CentralOffice.Domain.Finances;

public interface IDatabaseContext
{
    public DbSet<FinanceAccount> FinanceAccounts { get; }
    public DbSet<PensionInsuranceAccount> PensionInsuranceAccounts { get; }

    public DbSet<PensionInsuranceAccountActivity> PensionInsuranceAccountActivities { get; }
    public DbSet<PensionInsuranceAccountContributionActivity> PensionInsuranceAccountContributionActivities { get; }
    public DbSet<PensionInsuranceAccountReportActivity> PensionInsuranceAccountReportActivities { get; }

    public DbSet<FinanceKpi> FinanceKpis { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}