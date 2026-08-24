using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public sealed class SubscriptionService : ISubscriptionService
{
    private readonly List<Subscription> subscriptions = [];

    public IReadOnlyList<Subscription> GetAll() => subscriptions;

    public Subscription? Add(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return null;
        }

        var subscription = new Subscription(url.Trim());
        subscriptions.Add(subscription);
        return subscription;
    }
}