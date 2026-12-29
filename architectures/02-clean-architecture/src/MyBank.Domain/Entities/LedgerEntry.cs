using MyBank.Domain.Enums;

namespace MyBank.Domain.Entities;

/// <summary>
/// Lançamento confirmado. Imutável: correções são novos lançamentos compensatórios
/// (UPDATE e DELETE são bloqueados por trigger no banco).
/// </summary>
public sealed class LedgerEntry
{
    public Guid Id { get; init; }

    public Guid AccountId { get; init; }

    /// <summary>Ordem do lançamento na conta (1, 2, 3...).</summary>
    public long Sequence { get; init; }

    public EntryType Type { get; init; }

    /// <summary>Sempre positivo; o tipo define o sinal.</summary>
    public decimal Amount { get; init; }

    /// <summary>Saldo da conta logo após este lançamento; base da consulta de saldo histórico.</summary>
    public decimal BalanceAfter { get; init; }

    /// <summary>Instante atribuído pelo banco de dados (UTC).</summary>
    public DateTimeOffset RecordedAt { get; init; }

    public string? Description { get; init; }

    /// <summary>Chave enviada pelo cliente; única por conta.</summary>
    public string IdempotencyKey { get; init; } = string.Empty;
}
