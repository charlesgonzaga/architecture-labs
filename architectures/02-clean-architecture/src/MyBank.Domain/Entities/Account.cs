using MyBank.Domain.Enums;

namespace MyBank.Domain.Entities;

/// <summary>
/// Conta em BRL. Ela mesma protege o saldo: não há setter público, e o único caminho para
/// mudá-lo é <see cref="Record"/>, que recusa um débito sem saldo.
/// </summary>
public sealed class Account
{
    private Account()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>Titular (claim "sub" do token); usado na autorização por conta.</summary>
    public string OwnerId { get; private set; } = string.Empty;

    public decimal InitialBalance { get; private set; }

    public decimal Balance { get; private set; }

    /// <summary>Sequência do último lançamento da conta; 0 quando não há lançamentos.</summary>
    public long LastSequence { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public static Account Open(string? ownerId, decimal initialBalance, DateTimeOffset now)
    {
        var owner = LedgerRules.ValidateOwner(ownerId);
        var balance = LedgerRules.ValidateInitialBalance(initialBalance);

        return new Account
        {
            Id = Guid.CreateVersion7(),
            OwnerId = owner,
            InitialBalance = balance,
            Balance = balance,
            CreatedAt = now,
        };
    }

    public void EnsureOwnedBy(string requesterId)
    {
        if (OwnerId != requesterId)
        {
            throw new LedgerException(ErrorType.Forbidden, "forbidden", "A conta não pertence ao usuário autenticado.");
        }
    }

    /// <summary>Aplica um crédito ou débito e devolve o lançamento, já com sequência e saldo resultante.</summary>
    public LedgerEntry Record(EntryType type, decimal amount, string? description, string idempotencyKey, DateTimeOffset now)
    {
        var balanceAfter = type == EntryType.Credit ? Balance + amount : Balance - amount;
        if (balanceAfter < 0)
        {
            throw LedgerException.BusinessRule("insufficient_funds", "Saldo insuficiente para o débito.");
        }

        Balance = balanceAfter;
        LastSequence++;

        return new LedgerEntry
        {
            Id = Guid.CreateVersion7(),
            AccountId = Id,
            Sequence = LastSequence,
            Type = type,
            Amount = amount,
            BalanceAfter = balanceAfter,
            RecordedAt = now,
            Description = description,
            IdempotencyKey = idempotencyKey,
        };
    }
}
