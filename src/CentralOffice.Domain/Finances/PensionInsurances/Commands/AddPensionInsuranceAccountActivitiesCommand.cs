using Mediator;

namespace CentralOffice.Domain.Finances.PensionInsurances.Commands;

public sealed record AddPensionInsuranceAccountActivitiesCommand(int PensionInsuranceAccountId, string Name, IReadOnlyCollection<PensionInsuranceAccountActivity> Activities) : IRequest<IReadOnlyCollection<PensionInsuranceAccountActivity>>;

public sealed record AddPensionInsuranceAccountActivitiesCommandHandler(IDatabaseContext DatabaseContext, IMediator Mediator) : IRequestHandler<AddPensionInsuranceAccountActivitiesCommand, IReadOnlyCollection<PensionInsuranceAccountActivity>>
{
    public async ValueTask<IReadOnlyCollection<PensionInsuranceAccountActivity>> Handle(AddPensionInsuranceAccountActivitiesCommand request, CancellationToken cancellationToken)
    {
        var account = await DatabaseContext.PensionInsuranceAccounts.FindAsync(new object[] { request.PensionInsuranceAccountId }, cancellationToken);

        if (account is null)
            throw new InvalidOperationException($"Pension insurance account with id {request.PensionInsuranceAccountId} not found.");

        var activities = request.Activities.Select(activity =>
        {
            activity.PensionInsuranceAccountId = request.PensionInsuranceAccountId;
            return activity;
        }).ToList();

        DatabaseContext.PensionInsuranceAccountActivities.AddRange(activities);
        await DatabaseContext.SaveChangesAsync(cancellationToken);

        Mediator.Publish(new PensionInsuranceAccountActivitiesAddedNotification(request.PensionInsuranceAccountId, activities), cancellationToken);

        return activities;
    }
}
