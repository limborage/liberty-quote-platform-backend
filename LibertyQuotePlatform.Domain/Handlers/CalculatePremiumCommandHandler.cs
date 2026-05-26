using LibertyQuotePlatform.Domain.Interfaces;
using LibertyQuotePlatform.Domain.Models;

namespace LibertyQuotePlatform.Domain.Handlers;

public interface ICommandHandler<in TRequest, TResponse> where TRequest : ICommandRequest<TResponse>
{
    Task<TResponse> HandleAsync(TRequest command);
}

// Using your exact CalculateQuoteCommand model mapping!
public class CalculateQuoteCommandHandler : ICommandHandler<CalculateQuoteCommand, QuoteCalculatedEvent>
{
    private readonly IPricingEngine _pricingEngine;
    private readonly IEventStreamProducer _streamProducer;

    public CalculateQuoteCommandHandler(IPricingEngine pricingEngine, IEventStreamProducer streamProducer)
    {
        _pricingEngine = pricingEngine;
        _streamProducer = streamProducer;
    }

    public async Task<QuoteCalculatedEvent> HandleAsync(CalculateQuoteCommand command)
    {
        QuoteCalculatedEvent finalizedEvent = await _pricingEngine.ExecuteCalculationAsync(command);
        await _streamProducer.PublishQuoteCalculatedAsync(finalizedEvent);
        return finalizedEvent;
    }
}