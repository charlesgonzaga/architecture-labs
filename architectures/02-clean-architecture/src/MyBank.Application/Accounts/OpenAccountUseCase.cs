using MyBank.Application.Abstractions;
using MyBank.Domain.Entities;

namespace MyBank.Application.Accounts;

public sealed class OpenAccountUseCase(IAccountRepository accounts, IUnitOfWork unitOfWork)
{
    public Task<Account> ExecuteAsync(OpenAccountInput input, CancellationToken ct)
    {
        var account = Account.Open(input.OwnerId, input.InitialBalance, DateTimeOffset.UtcNow);

        return unitOfWork.ExecuteAsync(() =>
        {
            accounts.Add(account);
            return Task.FromResult(account);
        }, ct);
    }
}
