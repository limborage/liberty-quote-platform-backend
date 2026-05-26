using LibertyQuotePlatform.Domain.Models;

namespace LibertyQuotePlatform.Domain.Interfaces;

public interface IEventStreamProducer
{
    Task PublishQuoteCalculatedAsync(QuoteCalculatedEvent domainEvent);
}