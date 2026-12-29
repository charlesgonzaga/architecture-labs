using MyBank.Domain.Entities;

namespace MyBank.Application.Entries;

/// <param name="Replayed">A requisição repete uma já confirmada; nada novo foi gravado.</param>
public sealed record RegisterEntryOutput(LedgerEntry Entry, bool Replayed);
