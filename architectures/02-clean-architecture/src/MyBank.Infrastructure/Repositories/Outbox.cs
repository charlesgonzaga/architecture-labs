using Microsoft.EntityFrameworkCore;
using MyBank.Application.Abstractions;
using MyBank.Domain.Entities;
using MyBank.Infrastructure.Persistence;

namespace MyBank.Infrastructure.Repositories;

internal sealed class Outbox(MyBankDbContext db) : IOutbox
{
    public void Enqueue(LedgerEntry entry) =>
        db.OutboxMessages.Add(new OutboxMessage { EntryId = entry.Id, AccountId = entry.AccountId, CreatedAt = entry.RecordedAt });

    // SKIP LOCKED: vários workers dividem a fila sem pegar o mesmo evento.
    public async Task<IReadOnlyList<Guid>> TakeBatchAsync(int batchSize, CancellationToken ct)
    {
        var messages = await db.OutboxMessages
            .FromSql($"""
                SELECT * FROM mybank.outbox_messages
                WHERE processed_at IS NULL
                ORDER BY id
                LIMIT {batchSize}
                FOR UPDATE SKIP LOCKED
                """)
            .ToListAsync(ct);

        var now = DateTimeOffset.UtcNow;
        messages.ForEach(m => m.ProcessedAt = now);
        return [.. messages.Select(m => m.EntryId)];
    }

    public Task<int> CountPendingAsync(Guid accountId, CancellationToken ct) =>
        db.OutboxMessages.CountAsync(m => m.AccountId == accountId && m.ProcessedAt == null, ct);

    public async Task<OutboxBacklog> GetBacklogAsync(CancellationToken ct)
    {
        var pending = db.OutboxMessages.Where(m => m.ProcessedAt == null);
        return new OutboxBacklog(
            await pending.CountAsync(ct),
            await pending.MinAsync(m => (DateTimeOffset?)m.CreatedAt, ct));
    }
}
