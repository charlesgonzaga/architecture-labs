using MyBank.Application.Abstractions;

namespace MyBank.Application.DailyBalances;

/// <summary>Atraso da consolidação, para monitoramento.</summary>
public sealed class GetProjectionBacklogUseCase(IOutbox outbox)
{
    public Task<OutboxBacklog> ExecuteAsync(CancellationToken ct) => outbox.GetBacklogAsync(ct);
}
