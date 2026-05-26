using Microsoft.AspNetCore.Mvc.Filters;
using System;

namespace LibertyQuotePlatform.Api.Pipeline;

public class CorrelationTrackingFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.HttpContext.Request.Headers.TryGetValue("X-Correlation-Id", out var trackingId) || string.IsNullOrEmpty(trackingId))
        {
            trackingId = $"TX-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        }

        context.HttpContext.Items["CorrelationId"] = trackingId.ToString();

        context.HttpContext.Response.Headers.Append("X-Correlation-Id", trackingId);
    }

    public void OnActionExecuted(ActionExecutedContext context) { }
}