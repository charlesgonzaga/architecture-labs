using MyBank.Application.Abstractions;
using Npgsql;

namespace MyBank.Infrastructure.Persistence;

internal sealed class DatabaseUnavailabilityDetector : IUnavailabilityDetector
{
    public bool IsUnavailable(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            if (current is NpgsqlException { IsTransient: true } or TimeoutException)
            {
                return true;
            }
        }

        return false;
    }
}
