using Microsoft.EntityFrameworkCore;
using MyBank.Application.Abstractions;
using MyBank.Domain.Entities;
using MyBank.Infrastructure.Persistence;

namespace MyBank.Infrastructure.Repositories;

internal sealed class AccountRepository(MyBankDbContext db) : IAccountRepository
{
    public Task<Account?> FindAsync(Guid accountId, CancellationToken ct) =>
        db.Accounts.AsNoTracking().SingleOrDefaultAsync(a => a.Id == accountId, ct);

    public async Task<Account?> FindAndLockAsync(Guid accountId, CancellationToken ct)
    {
        var accounts = await db.Accounts
            .FromSql($"SELECT * FROM mybank.accounts WHERE id = {accountId} FOR UPDATE")
            .ToListAsync(ct);
        return accounts.SingleOrDefault();
    }

    public void Add(Account account) => db.Accounts.Add(account);
}
