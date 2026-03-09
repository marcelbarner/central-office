using Mediator;

using Microsoft.EntityFrameworkCore;

namespace CentralOffice.Domain.Finances.PensionInsurances.Commands;

public sealed record PensionInsuranceAccountActivitiesAddedNotification(int PensionInsuranceAccountId, List<PensionInsuranceAccountActivity> Activities): INotification;
public record PensionInsuranceAccountActivitiesAddedNotificationHandler(IDatabaseContext DatabaseContext) : INotificationHandler<PensionInsuranceAccountActivitiesAddedNotification>
{
    public async ValueTask Handle(PensionInsuranceAccountActivitiesAddedNotification notification, CancellationToken cancellationToken)
    {
        var account = await DatabaseContext.PensionInsuranceAccounts.FindAsync(new object[] { notification.PensionInsuranceAccountId }, cancellationToken) 
            ?? throw new InvalidOperationException($"Pension insurance account with id {notification.PensionInsuranceAccountId} not found.");
            
        var latestReport = await DatabaseContext.PensionInsuranceAccountReportActivities
            .Where(report => report.PensionInsuranceAccountId == notification.PensionInsuranceAccountId)
            .OrderByDescending(report => report.Date)
            .FirstOrDefaultAsync(cancellationToken);
        
        if (latestReport is not null)
        {
            account.Balance = latestReport.Balance;
            account.GuaranteedCapital = latestReport.GuaranteedCapital ?? 0;
            account.GuaranteedPension = latestReport.GuaranteedPension ?? 0;
        }
    }
}