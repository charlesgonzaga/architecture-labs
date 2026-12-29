using MyBank.Domain.Entities;

namespace MyBank.Application.DailyBalances;

/// <summary>Consolidação de um período e quantos lançamentos da conta ainda não entraram nela.</summary>
public sealed record DailyBalancesOutput(IReadOnlyList<DailyBalance> Days, int PendingEntries);
