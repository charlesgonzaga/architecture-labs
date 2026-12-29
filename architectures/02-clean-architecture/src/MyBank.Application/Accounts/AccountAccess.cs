using MyBank.Application.Abstractions;
using MyBank.Domain;
using MyBank.Domain.Entities;

namespace MyBank.Application.Accounts;

/// <summary>Regra comum às consultas: a conta existe e pertence a quem pede.</summary>
internal static class AccountAccess
{
    public static async Task<Account> GetOwnedAsync(this IAccountRepository accounts, Guid accountId, string requesterId, CancellationToken ct)
    {
        var account = await accounts.FindAsync(accountId, ct) ?? throw NotFound();
        account.EnsureOwnedBy(requesterId);
        return account;
    }

    public static LedgerException NotFound() => LedgerException.NotFound("account_not_found", "Conta não encontrada.");
}
