using System.Text.Json;

namespace MyBank.Tests.Contract;

/// <summary>Todas as arquiteturas publicam as mesmas rotas. Um exemplo pode ter outras, a mais.</summary>
[Collection(SharedApi.Name)]
public sealed class OpenApiTests(ApiFixture api)
{
    [Theory]
    [InlineData("/api/v1/accounts", "post")]
    [InlineData("/api/v1/accounts/{accountId}/entries", "post")]
    [InlineData("/api/v1/accounts/{accountId}/entries/{entryId}", "get")]
    [InlineData("/api/v1/accounts/{accountId}/balance", "get")]
    [InlineData("/api/v1/accounts/{accountId}/daily-balances", "get")]
    public async Task Documento_OpenAPI_descreve_a_rota(string path, string method)
    {
        using var client = api.CreateClient();

        using var document = JsonDocument.Parse(await client.GetStringAsync(new Uri("/openapi/v1.json", UriKind.Relative)));

        var paths = document.RootElement.GetProperty("paths").EnumerateObject().ToDictionary(p => p.Name.TrimEnd('/'), p => p.Value);
        Assert.True(paths[path].TryGetProperty(method, out _));
    }
}
