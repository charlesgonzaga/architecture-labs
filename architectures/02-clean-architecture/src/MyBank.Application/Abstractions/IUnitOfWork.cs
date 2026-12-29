namespace MyBank.Application.Abstractions;

public interface IUnitOfWork
{
    /// <summary>Executa o trabalho em uma transação: confirma no fim ou, se houver exceção, desfaz tudo.</summary>
    Task<T> ExecuteAsync<T>(Func<Task<T>> work, CancellationToken ct);
}
