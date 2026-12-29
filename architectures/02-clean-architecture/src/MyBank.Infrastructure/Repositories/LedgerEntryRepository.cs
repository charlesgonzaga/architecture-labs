using Microsoft.EntityFrameworkCore;
using MyBank.Application.Abstractions;
using MyBank.Domain.Entities;
using MyBank.Infrastructure.Persistence;

namespace MyBank.Infrastructure.Repositories;

internal sealed class LedgerEntryRepository(MyBankDbContext db) : ILedgerEntryRepository
{
    public Task<LedgerEntry?> FindAsync(Guid accountId, Guid entryId, CancellationToken ct) =>
        db.LedgerEntries.AsNoTracking().SingleOrDefaultAsync(e => e.AccountId == accountId && e.Id == entryId, ct);

    public Task<LedgerEntry?> FindByIdempotencyKeyAsync(Guid accountId, string key, CancellationToken ct) =>
        db.LedgerEntries.AsNoTracking().SingleOrDefaultAsync(e => e.AccountId == accountId && e.IdempotencyKey == key, ct);

    public Task<LedgerEntry?> FindLastUntilAsync(Guid accountId, DateTimeOffset instant, CancellationToken ct) =>
        db.LedgerEntries
            .AsNoTracking()
            .Where(e => e.AccountId == accountId && e.RecordedAt <= instant)
            .OrderByDescending(e => e.RecordedAt)
            .ThenByDescending(e => e.Sequence)
            .FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyList<LedgerEntry>> ListAsync(IReadOnlyCollection<Guid> entryIds, CancellationToken ct) =>
        await db.LedgerEntries.AsNoTracking().Where(e => entryIds.Contains(e.Id)).ToListAsync(ct);

    public void Add(LedgerEntry entry) => db.LedgerEntries.Add(entry);
}
