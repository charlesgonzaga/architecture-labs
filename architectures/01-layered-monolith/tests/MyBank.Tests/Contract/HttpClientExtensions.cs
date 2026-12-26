using System.Net.Http.Json;

namespace MyBank.Tests.Contract;

internal static class HttpClientExtensions
{
    public static Task<HttpResponseMessage> PostEntryAsync(this HttpClient client, Guid accountId, string? key, object body)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"/api/v1/accounts/{accountId}/entries")
        {
            Content = JsonContent.Create(body),
        };
        if (key is not null)
        {
            request.Headers.Add("Idempotency-Key", key);
        }

        return client.SendAsync(request);
    }

    public static Task<HttpResponseMessage> PostEntryAsync(this HttpClient client, Guid accountId, string key, string type, decimal amount) =>
        client.PostEntryAsync(accountId, key, new { type, amount, currency = "BRL" });

    public static async Task<decimal> GetBalanceAsync(this HttpClient client, Guid accountId, string? at = null)
    {
        var url = $"/api/v1/accounts/{accountId}/balance" + (at is null ? string.Empty : $"?at={Uri.EscapeDataString(at)}");
        var response = await client.GetFromJsonAsync<BalanceModel>(url);
        return response!.Balance;
    }

    /// <summary>Consolidado de ontem a amanhã (UTC): tolera a virada do dia durante o teste.</summary>
    public static async Task<DailyBalancesModel> GetDailyBalancesAsync(this HttpClient client, Guid accountId)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var url = $"/api/v1/accounts/{accountId}/daily-balances?from={today.AddDays(-1):yyyy-MM-dd}&to={today.AddDays(1):yyyy-MM-dd}";
        return (await client.GetFromJsonAsync<DailyBalancesModel>(url))!;
    }

    public static async Task<string?> ErrorCodeAsync(this HttpResponseMessage response)
    {
        var problem = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
        return problem?.GetValueOrDefault("code")?.ToString();
    }
}
