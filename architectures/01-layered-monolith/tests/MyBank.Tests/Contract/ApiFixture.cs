using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Npgsql;
using Testcontainers.PostgreSql;

namespace MyBank.Tests.Contract;

/// <summary>
/// API completa (Development) sobre um PostgreSQL real e descartável. Travas, transações e
/// constraints só são demonstradas de verdade no banco real. Cada teste cria suas próprias contas.
/// </summary>
public sealed class ApiFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    // Sem fsync: o banco é descartável, e gravar em disco só importaria se a máquina caísse no meio do
    // teste. Travas, isolamento e constraints funcionam exatamente igual.
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:17-alpine")
        .WithCommand("-c", "fsync=off", "-c", "synchronous_commit=off", "-c", "full_page_writes=off")
        .Build();

    private IReadOnlyDictionary<string, string> _settings = new Dictionary<string, string>();

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        _settings = await ArchitectureAdapter.StartInfrastructureAsync();
        _ = Services; // sobe a API, que aplica as migrations em Development
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await ArchitectureAdapter.StopInfrastructureAsync();
        await _postgres.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:MyBankDb", _postgres.GetConnectionString());
        foreach (var (key, value) in _settings)
        {
            builder.UseSetting(key, value);
        }
    }

    public async Task<HttpClient> ClientForAsync(string subject, params string[] roles)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/dev/token", new { subject, roles });
        response.EnsureSuccessStatusCode();
        var token = await response.Content.ReadFromJsonAsync<TokenModel>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token!.AccessToken);
        return client;
    }

    public async Task<Guid> CreateAccountAsync(string owner, decimal initialBalance)
    {
        using var admin = await ClientForAsync("admin", "accounts-admin");
        var response = await admin.PostAsJsonAsync("/api/v1/accounts", new { ownerId = owner, initialBalance });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AccountModel>())!.Id;
    }

    /// <summary>Executa o mesmo código do worker até não haver mais nada a consolidar.</summary>
    public Task RunWorkerUntilIdleAsync(int batchSize = 500) => ArchitectureAdapter.RunWorkerUntilIdleAsync(Services, batchSize);

    /// <summary>Conta direto na tabela: prova o que foi gravado sem confiar na própria API.</summary>
    public async Task<long> CountEntriesAsync(Guid accountId) =>
        (long)(await ScalarAsync($"SELECT count(*) FROM {ArchitectureAdapter.LedgerEntriesTable} WHERE account_id = '{accountId}'"))!;

    public async Task<object?> ScalarAsync(string sql)
    {
        await using var connection = new NpgsqlConnection(_postgres.GetConnectionString());
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        return await command.ExecuteScalarAsync();
    }
}
