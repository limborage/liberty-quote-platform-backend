using System.Threading.Tasks;
using LibertyQuotePlatform.Domain.Interfaces;
using LibertyQuotePlatform.Domain.Models;

namespace LibertyQuotePlatform.Domain.Orchestration;

public class QuoteOrcherstrationService : IQuoteOrchestrationService
{
    private readonly IPricingEngine _pricingEngine;
    private readonly IEventStreamProducer _streamProducer;

    public QuoteOrcherstrationService(
        IPricingEngine pricingEngine, 
        IEventStreamProducer streamProducer
    )
    {
        _pricingEngine = pricingEngine;
        _streamProducer = streamProducer;
    }

    public async Task<QuoteCalculatedEvent> ProcessQuoteWorkflowAsync(CalculateQuoteCommand command)
    {
        QuoteCalculatedEvent finalizedEvent =  await _pricingEngine.ExecuteCalculationAsync(command);
        await _streamProducer.PublishQuoteCalculatedAsync(finalizedEvent);
        return finalizedEvent;
    }
}