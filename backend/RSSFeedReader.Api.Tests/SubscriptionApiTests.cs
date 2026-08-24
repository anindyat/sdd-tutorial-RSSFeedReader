using Microsoft.AspNetCore.Mvc;
using RSSFeedReader.Api.Controllers;
using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Tests;

public sealed class SubscriptionApiTests
{
    [Fact]
    public void GetAll_ReturnsOkWithCurrentSubscriptions()
    {
        var service = new SubscriptionService();
        service.Add("https://example.com/feed.xml");

        var result = new SubscriptionsController(service).GetAll().Result;

        var response = Assert.IsType<OkObjectResult>(result);
        var subscriptions = Assert.IsAssignableFrom<IReadOnlyList<Subscription>>(response.Value);
        Assert.Single(subscriptions);
    }

    [Fact]
    public void Add_NonEmptyUrlReturnsCreated()
    {
        var result = new SubscriptionsController(new SubscriptionService())
            .Add(new SubscriptionRequest("https://example.com/feed.xml"));

        var response = Assert.IsType<CreatedResult>(result.Result);
        Assert.Equal(201, response.StatusCode);
    }

    [Fact]
    public void Add_EmptyUrlReturnsBadRequest()
    {
        var service = new SubscriptionService();
        var result = new SubscriptionsController(service).Add(new SubscriptionRequest(" "));

        Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Empty(service.GetAll());
    }
}