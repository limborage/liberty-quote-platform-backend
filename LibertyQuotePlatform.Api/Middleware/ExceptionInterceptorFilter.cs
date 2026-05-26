using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;

namespace LibertyQuotePlatform.Api.Middleware;

public class ExceptionInterceptorFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var errorPayload = new
        {
            Error = "Platform transactional core execution failure encountered.",
            TraceId = context.HttpContext.Items["CorrelationId"]?.ToString(),
            DiagnosticMessage = context.Exception.Message
        };

        context.Result = new ObjectResult(errorPayload)
        {
            StatusCode = (int)HttpStatusCode.InternalServerError
        };

        context.ExceptionHandled = true;
    }
}