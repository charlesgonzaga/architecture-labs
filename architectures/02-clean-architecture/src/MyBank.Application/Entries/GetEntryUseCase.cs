using MyBank.Application.Abstractions;
using MyBank.Application.Accounts;
using MyBank.Domain;
using MyBank.Domain.Entities;

namespace MyBank.Application.Entries;

public sealed class GetEntryUseCase(IAccountRepository accounts, ILedgerEntryRepository entries)
{
    public async Task<LedgerEntry> ExecuteAsync(Guid accountId, Guid entryId, string requesterId, CancellationToken ct)
    {
        await accounts.GetOwnedAsync(accountId, requesterId, ct);
        return await entries.FindAsync(accountId, entryId, ct)
            ?? throw LedgerException.NotFound("entry_not_found", "Lançamento não encontrado.");
    }
}
