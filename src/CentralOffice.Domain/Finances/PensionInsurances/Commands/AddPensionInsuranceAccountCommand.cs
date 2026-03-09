using Mediator;

namespace CentralOffice.Domain.Finances.PensionInsurances.Commands;
public sealed record AddPensionInsuranceAccountCommand(string Name) : IRequest<int>;

public sealed record AddPensionInsuranceAccountCommandHandler(IDatabaseContext DatabaseContext) : IRequestHandler<AddPensionInsuranceAccountCommand, int>
{
    public async ValueTask<int> Handle(AddPensionInsuranceAccountCommand request, CancellationToken cancellationToken)
    {
        var account = new PensionInsuranceAccount
        {
            Name = request.Name,
            Balance = 0
        };

        DatabaseContext.PensionInsuranceAccounts.Add(account);
        await DatabaseContext.SaveChangesAsync(cancellationToken);

        return account.Id;
    }
}