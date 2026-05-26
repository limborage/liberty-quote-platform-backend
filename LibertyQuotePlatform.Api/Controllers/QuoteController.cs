using Microsoft.AspNetCore.Mvc;
using LibertyQuotePlatform.Api.Models;
using LibertyQuotePlatform.Domain.Models;
using LibertyQuotePlatform.Domain.Handlers;

namespace LibertyQuotePlatform.Api.Controllers;

[ApiController]
[Route("api/v1/platform/quotes")]
public class QuoteController : ControllerBase
{
    private readonly ICommandHandler<CalculateQuoteCommand, QuoteCalculatedEvent> _commandHandler;

    public QuoteController(ICommandHandler<CalculateQuoteCommand, QuoteCalculatedEvent> commandHandler)
    {
        _commandHandler = commandHandler;
    }

    [HttpPost("calculate")]
    public async Task<IActionResult> CalculateAndStreamPremium([FromBody] CalculateQuoteRequest request)
    {
        var correlationId = HttpContext.Items["CorrelationId"]?.ToString() ?? "UNKNOWN";

        var command = new CalculateQuoteCommand(
            BaseAmount: request.BaseAmount,
            TargetCurrency: request.TargetCurrency,
            CorrelationId: correlationId,
            OperatorId: request.OperatorId
        );

        var resultFact = await _commandHandler.HandleAsync(command);
        
        return Ok(new { Success = true, Payload = resultFact });
    }
}