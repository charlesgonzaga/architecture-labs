using MyBank.Domain.Entities;

namespace MyBank.Application.Abstractions;

/// <summary>Fila de lançamentos a consolidar, gravada na mesma transação do lançamento.</summary>
public interface IOutbox
{
    void Enqueue(LedgerEntry entry);

    /// <summary>
    /// Retira até <paramref name="batchSize"/> lançamentos da fila e devolve seus ids; outro worker
    /// não recebe os mesmos. Só vale com a transação confirmada: se ela falhar, eles voltam à fila.
    /// </summary>
    Task<IReadOnlyList<Guid>> TakeBatchAsync(int batchSize, CancellationToken ct);

    Task<int> CountPendingAsync(Guid accountId, CancellationToken ct);

    Task<OutboxBacklog> GetBacklogAsync(CancellationToken ct);
}
