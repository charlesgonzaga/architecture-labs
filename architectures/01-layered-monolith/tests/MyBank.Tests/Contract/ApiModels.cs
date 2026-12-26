namespace MyBank.Tests.Contract;

// O contrato HTTP visto por um cliente. Os testes não usam os tipos da API de propósito:
// uma mudança acidental no JSON quebra aqui, em qualquer arquitetura.

public sealed record AccountModel(Guid Id, string OwnerId, string Currency, decimal InitialBalance, decimal Balance, DateTimeOffset CreatedAt);

public sealed record EntryModel(
    Guid Id,
    Guid AccountId,
    long Sequence,
    string Type,
    decimal Amount,
    string Currency,
    decimal BalanceAfter,
    DateTimeOffset RecordedAt,
    string? Description);

public sealed record BalanceModel(Guid AccountId, decimal Balance, string Currency, DateTimeOffset? At);

public sealed record DailyBalancesModel(
    Guid AccountId,
    string Currency,
    DateOnly From,
    DateOnly To,
    ProjectionModel Projection,
    IReadOnlyList<DayModel> Days);

public sealed record ProjectionModel(int PendingEntries, bool UpToDate);

public sealed record DayModel(
    DateOnly Date,
    decimal OpeningBalance,
    decimal TotalCredits,
    decimal TotalDebits,
    decimal ClosingBalance,
    int EntryCount);

public sealed record TokenModel(string AccessToken, DateTimeOffset ExpiresAt);
