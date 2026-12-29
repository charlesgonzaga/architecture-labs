using MyBank.Application.Abstractions;
using MyBank.Application.Accounts;
using MyBank.Domain;

namespace MyBank.Application.DailyBalances;

public sealed class GetDailyBalancesUseCase(IAccountRepository accounts, IDailyBalanceRepository dailyBalances, IOutbox outbox)
{
    public async Task<DailyBalancesOutput> ExecuteAsync(Guid accountId, string requesterId, DateOnly from, DateOnly to, CancellationToken ct)
    {
        LedgerRules.ValidateDateRange(from, to);
        await accounts.GetOwnedAsync(accountId, requesterId, ct);

        var days = await dailyBalances.ListAsync(accountId, from, to, ct);
        return new DailyBalancesOutput(days, await outbox.CountPendingAsync(accountId, ct));
    }
}
