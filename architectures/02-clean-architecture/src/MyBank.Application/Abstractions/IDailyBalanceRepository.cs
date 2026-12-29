using MyBank.Domain.Entities;

namespace MyBank.Application.Abstractions;

public interface IDailyBalanceRepository
{
    Task<IReadOnlyList<DailyBalance>> ListAsync(Guid accountId, DateOnly firstDay, DateOnly lastDay, CancellationToken ct);

    /// <summary>Soma um resumo parcial ao dia já consolidado. O resultado não depende da ordem das chamadas.</summary>
    Task AccumulateAsync(DailyBalance summary, CancellationToken ct);
}
