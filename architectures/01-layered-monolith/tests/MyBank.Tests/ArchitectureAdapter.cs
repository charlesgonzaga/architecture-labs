using Microsoft.Extensions.DependencyInjection;
using MyBank.Core.Ledger;

namespace MyBank.Tests;

/// <summary>
/// Único ponto que muda de uma arquitetura para outra: onde ficam as tabelas e como rodar a
/// consolidação. Tudo em <c>Contract/</c> é idêntico em todos os exemplos do repositório.
/// </summary>
internal static class ArchitectureAdapter
{
    public const string LedgerEntriesTable = "mybank.ledger_entries";

    public const string DailyBalancesTable = "mybank.daily_balances";

    /// <summary>Zera o consolidado e devolve todos os eventos para a fila. O razão não é tocado.</summary>
    public const string ResetProjectionSql = """
        BEGIN;
        TRUNCATE mybank.daily_balances;
        UPDATE mybank.outbox_messages SET processed_at = NULL;
        COMMIT;
        """;

    /// <summary>Infraestrutura além do PostgreSQL; devolve as configurações que a API precisa.</summary>
    public static Task<IReadOnlyDictionary<string, string>> StartInfrastructureAsync() =>
        Task.FromResult<IReadOnlyDictionary<string, string>>(new Dictionary<string, string>());

    public static Task StopInfrastructureAsync() => Task.CompletedTask;

    /// <summary>Executa o mesmo código do worker até a fila esvaziar.</summary>
    public static async Task RunWorkerUntilIdleAsync(IServiceProvider services, int batchSize)
    {
        int processed;
        do
        {
            await using var scope = services.CreateAsyncScope();
            processed = await scope.ServiceProvider.GetRequiredService<DailyBalanceProjector>().ProcessBatchAsync(batchSize, CancellationToken.None);
        }
        while (processed > 0);
    }
}
