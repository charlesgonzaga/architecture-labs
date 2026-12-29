using Microsoft.EntityFrameworkCore;
using MyBank.Application.Abstractions;
using MyBank.Domain.Entities;
using MyBank.Infrastructure.Persistence;

namespace MyBank.Infrastructure.Repositories;

internal sealed class DailyBalanceRepository(MyBankDbContext db) : IDailyBalanceRepository
{
    public async Task<IReadOnlyList<DailyBalance>> ListAsync(Guid accountId, DateOnly firstDay, DateOnly lastDay, CancellationToken ct) =>
        await db.DailyBalances
            .AsNoTracking()
            .Where(d => d.AccountId == accountId && d.Date >= firstDay && d.Date <= lastDay)
            .OrderBy(d => d.Date)
            .ToListAsync(ct);

    /// <summary>
    /// Abertura e fechamento ficam com o lançamento de menor e maior sequência, então o
    /// resultado não depende da ordem em que os lotes chegam.
    /// </summary>
    public Task AccumulateAsync(DailyBalance summary, CancellationToken ct) =>
        db.Database.ExecuteSqlAsync($"""
            INSERT INTO mybank.daily_balances AS d
                (account_id, date, opening_balance, total_credits, total_debits, closing_balance,
                 entry_count, first_sequence, last_sequence, updated_at)
            VALUES ({summary.AccountId}, {summary.Date}, {summary.OpeningBalance}, {summary.TotalCredits}, {summary.TotalDebits}, {summary.ClosingBalance},
                    {summary.EntryCount}, {summary.FirstSequence}, {summary.LastSequence}, now())
            ON CONFLICT (account_id, date) DO UPDATE SET
                total_credits = d.total_credits + EXCLUDED.total_credits,
                total_debits = d.total_debits + EXCLUDED.total_debits,
                entry_count = d.entry_count + EXCLUDED.entry_count,
                opening_balance = CASE WHEN EXCLUDED.first_sequence < d.first_sequence
                                       THEN EXCLUDED.opening_balance ELSE d.opening_balance END,
                closing_balance = CASE WHEN EXCLUDED.last_sequence > d.last_sequence
                                       THEN EXCLUDED.closing_balance ELSE d.closing_balance END,
                first_sequence = LEAST(d.first_sequence, EXCLUDED.first_sequence),
                last_sequence = GREATEST(d.last_sequence, EXCLUDED.last_sequence),
                updated_at = now()
            """, ct);
}
