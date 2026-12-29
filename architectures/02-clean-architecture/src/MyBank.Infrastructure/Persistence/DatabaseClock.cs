using Microsoft.EntityFrameworkCore;
using MyBank.Application.Abstractions;

namespace MyBank.Infrastructure.Persistence;

internal sealed class DatabaseClock(MyBankDbContext db) : IClock
{
    public Task<DateTimeOffset> UtcNowAsync(CancellationToken ct) =>
        db.Database.SqlQuery<DateTimeOffset>($"SELECT clock_timestamp() AS \"Value\"").SingleAsync(ct);
}
