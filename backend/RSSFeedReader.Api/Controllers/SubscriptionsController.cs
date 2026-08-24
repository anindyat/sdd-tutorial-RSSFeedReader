using Microsoft.AspNetCore.Mvc;
using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Controllers;

[ApiController]
[Route("api/subscriptions")]
public sealed class SubscriptionsController(ISubscriptionService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<IReadOnlyList<Subscription>> GetAll() => Ok(service.GetAll());

    [HttpPost]
    public ActionResult<Subscription> Add(SubscriptionRequest request)
    {
        var subscription = service.Add(request.Url);
        return subscription is null
            ? BadRequest(new { message = "A subscription URL is required." })
            : Created("api/subscriptions", subscription);
    }
}