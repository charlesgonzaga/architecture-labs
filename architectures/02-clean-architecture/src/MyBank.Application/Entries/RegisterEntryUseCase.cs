using MyBank.Application.Abstractions;
using MyBank.Application.Accounts;
using MyBank.Domain;
using MyBank.Domain.Entities;

namespace MyBank.Application.Entries;

/// <summary>
/// Registra um crédito ou débito. Em uma única transação: trava a conta, trata a idempotência,
/// pede à conta que aplique o lançamento e grava lançamento, novo saldo e evento da consolidação.
/// </summary>
public sealed class RegisterEntryUseCase(
    IAccountRepository accounts,
    ILedgerEntryRepository entries,
    IOutbox outbox,
    IClock clock,
    IUnitOfWork unitOfWork)
{
    public Task<RegisterEntryOutput> ExecuteAsync(RegisterEntryInput input, CancellationToken ct)
    {
        var key = LedgerRules.ValidateIdempotencyKey(input.IdempotencyKey);
        var type = LedgerRules.ParseType(input.Type);
        var amount = LedgerRules.ValidateAmount(input.Amount, input.Currency);
        var description = LedgerRules.NormalizeDescription(input.Description);

        return unitOfWork.ExecuteAsync(async () =>
        {
            var account = await accounts.FindAndLockAsync(input.AccountId, ct) ?? throw AccountAccess.NotFound();
            account.EnsureOwnedBy(input.RequesterId);

            var existing = await entries.FindByIdempotencyKeyAsync(account.Id, key, ct);
            if (existing is not null)
            {
                LedgerRules.EnsureSameRequest(existing, type, amount, description);
                return new RegisterEntryOutput(existing, Replayed: true);
            }

            // Relógio lido depois da trava: a ordem dos instantes segue a sequência da conta.
            var entry = account.Record(type, amount, description, key, await clock.UtcNowAsync(ct));
            entries.Add(entry);
            outbox.Enqueue(entry);

            return new RegisterEntryOutput(entry, Replayed: false);
        }, ct);
    }
}
