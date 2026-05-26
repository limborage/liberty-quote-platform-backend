using System.Text.Json;
using Confluent.Kafka;
using LibertyQuotePlatform.Domain.Models;
using LibertyQuotePlatform.Domain.Interfaces;

namespace LibertyQuotePlatform.Infrastructure.Kafka;

public class KafkaEventProducer : IEventStreamProducer
{
    private readonly IProducer<string, string> _producer;
    private const string KafkaTopic = "insurance.quotes.lifecycle";

    public KafkaEventProducer()
    {
        var config = new ProducerConfig
        {
          BootstrapServers = "localhost:9092",
          Acks = Acks.All,
          EnableIdempotence = true  
        };

        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public async Task PublishQuoteCalculatedAsync(QuoteCalculatedEvent domainEvent)
    {
        try
        {
            var serializedMessage = JsonSerializer.Serialize(domainEvent);
            var messagePayload = new Message<string, string>
            {
                Key = domainEvent.CorrelationId,
                Value = serializedMessage
            };

            await _producer.ProduceAsync(KafkaTopic, messagePayload);
        } catch (Exception ex)
        {
            throw new InvalidOperationException($"Event streaming backbone write operation failed: {ex.Message}", ex);
        }
    }
}