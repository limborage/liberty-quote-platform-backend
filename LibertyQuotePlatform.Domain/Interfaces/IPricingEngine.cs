using System.Threading.Tasks;
using LibertyQuotePlatform.Domain.Models;

namespace LibertyQuotePlatform.Domain.Interfaces;

public interface IPricingEngine
{
    Task<QuoteCalculatedEvent> ExecuteCalculationAsync(CalculateQuoteCommand command);
}