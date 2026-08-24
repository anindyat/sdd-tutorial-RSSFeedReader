using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Tests;

public sealed class SubscriptionServiceTests
{
    [Fact]
    public void Add_AppendsSubscriptionsInInsertionOrderAndAllowsDuplicates()
    {
        var service = new SubscriptionService();

        service.Add("https://example.com/feed.xml");
        service.Add("https://example.org/atom.xml");
        service.Add("https://example.com/feed.xml");

        Assert.Equal(
            ["https://example.com/feed.xml", "https://example.org/atom.xml", "https://example.com/feed.xml"],
            service.GetAll().Select(subscription => subscription.Url));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Add_EmptyValueDoesNotChangeList(string? url)
    {
        var service = new SubscriptionService();

        Assert.Null(service.Add(url));
        Assert.Empty(service.GetAll());
    }
}