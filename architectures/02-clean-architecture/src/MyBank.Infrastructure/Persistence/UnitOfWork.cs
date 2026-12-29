using MyBank.Application.Abstractions;

namespace MyBank.Infrastructure.Persistence;

internal sealed class UnitOfWork(MyBankDbContext db) : IUnitOfWork
{
    public async Task<T> ExecuteAsync<T>(Func<Task<T>> work, CancellationToken ct)
    {
        // Sem commit, o dispose da transação desfaz tudo.
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var result = await work();
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return result;
    }
}
