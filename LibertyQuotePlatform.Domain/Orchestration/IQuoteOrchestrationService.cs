using System.Threading.Tasks;
using LibertyQuotePlatform.Domain.Models;

namespace LibertyQuotePlatform.Domain.Orchestration;

public interface IQuoteOrchestrationService
{
    Task<QuoteCalculatedEvent> ProcessQuoteWorkflowAsync(CalculateQuoteCommand command);
}