using MyBank.Domain.Entities;

namespace MyBank.Application.Abstractions;

public interface IAccountRepository
{
    Task<Account?> FindAsync(Guid accountId, CancellationToken ct);

    /// <summary>
    /// Lê a conta e impede que outra transação a altere até o fim da atual: lançamentos da mesma
    /// conta entram em fila. A garantia faz parte do contrato, não é detalhe da implementação.
    /// </summary>
    Task<Account?> FindAndLockAsync(Guid accountId, CancellationToken ct);

    void Add(Account account);
}
