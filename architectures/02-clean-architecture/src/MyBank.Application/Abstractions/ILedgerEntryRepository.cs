using MyBank.Domain.Entities;

namespace MyBank.Application.Abstractions;

public interface ILedgerEntryRepository
{
    Task<LedgerEntry?> FindAsync(Guid accountId, Guid entryId, CancellationToken ct);

    Task<LedgerEntry?> FindByIdempotencyKeyAsync(Guid accountId, string key, CancellationToken ct);

    /// <summary>Último lançamento da conta registrado até o instante, inclusive.</summary>
    Task<LedgerEntry?> FindLastUntilAsync(Guid accountId, DateTimeOffset instant, CancellationToken ct);

    Task<IReadOnlyList<LedgerEntry>> ListAsync(IReadOnlyCollection<Guid> entryIds, CancellationToken ct);

    void Add(LedgerEntry entry);
}
