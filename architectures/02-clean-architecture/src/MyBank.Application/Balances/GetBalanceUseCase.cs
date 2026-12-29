using MyBank.Application.Abstractions;
using MyBank.Application.Accounts;

namespace MyBank.Application.Balances;

/// <summary>Saldo atual ou em um instante passado. O histórico vem sempre do razão, nunca do consolidado.</summary>
public sealed class GetBalanceUseCase(IAccountRepository accounts, ILedgerEntryRepository entries)
{
    public async Task<decimal> ExecuteAsync(Guid accountId, string requesterId, DateTimeOffset? at, CancellationToken ct)
    {
        var account = await accounts.GetOwnedAsync(accountId, requesterId, ct);
        if (at is null)
        {
            return account.Balance;
        }

        // Sem lançamento até o instante, vale o saldo inicial.
        var last = await entries.FindLastUntilAsync(accountId, at.Value.ToUniversalTime(), ct);
        return last?.BalanceAfter ?? account.InitialBalance;
    }
}
