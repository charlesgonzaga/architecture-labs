using MyBank.Application.Abstractions;
using MyBank.Domain;

namespace MyBank.Application.DailyBalances;

/// <summary>
/// Consome a outbox e atualiza a consolidação diária. Retirar o lote da fila e aplicá-lo
/// é uma transação só: se algo falhar, o lote volta para a fila, sem perda nem duplicidade.
/// </summary>
public sealed class ConsolidateDailyBalancesUseCase(
    IOutbox outbox,
    ILedgerEntryRepository entries,
    IDailyBalanceRepository dailyBalances,
    IUnitOfWork unitOfWork)
{
    /// <returns>Quantidade de eventos processados (0 quando a fila está vazia).</returns>
    public Task<int> ExecuteAsync(int batchSize, CancellationToken ct) => unitOfWork.ExecuteAsync(async () =>
    {
        var entryIds = await outbox.TakeBatchAsync(batchSize, ct);
        if (entryIds.Count == 0)
        {
            return 0;
        }

        var batch = await entries.ListAsync(entryIds, ct);

        // Ordem fixa (conta, dia) para que workers concorrentes travem as linhas na mesma ordem.
        var days = batch
            .GroupBy(e => (e.AccountId, Date: DateOnly.FromDateTime(e.RecordedAt.UtcDateTime)))
            .OrderBy(g => g.Key.AccountId)
            .ThenBy(g => g.Key.Date);
        foreach (var day in days)
        {
            await dailyBalances.AccumulateAsync(LedgerRules.SummarizeDay(day.Key.AccountId, day.Key.Date, [.. day]), ct);
        }

        return entryIds.Count;
    }, ct);
}
