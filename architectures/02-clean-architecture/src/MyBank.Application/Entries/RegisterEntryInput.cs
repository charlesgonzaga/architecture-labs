namespace MyBank.Application.Entries;

public sealed record RegisterEntryInput(
    Guid AccountId,
    string RequesterId,
    string? IdempotencyKey,
    string? Type,
    decimal Amount,
    string? Currency,
    string? Description);
