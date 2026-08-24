using System.Net.Http.Json;

namespace RSSFeedReader.UI;

public sealed class SubscriptionClient(HttpClient httpClient)
{
    public async Task<List<Subscription>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await httpClient.GetFromJsonAsync<List<Subscription>>("subscriptions", cancellationToken) ?? [];

    public async Task<bool> AddAsync(string url, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync("subscriptions", new { url }, cancellationToken);
        return response.IsSuccessStatusCode;
    }
}

public sealed record Subscription(string Url);