using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public interface ISubscriptionService
{
    IReadOnlyList<Subscription> GetAll();
    Subscription? Add(string? url);
}