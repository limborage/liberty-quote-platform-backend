using System.Net.Http.Json;
using LibertyQuotePlatform.Domain.Interfaces;
using LibertyQuotePlatform.Domain.Models;
using LibertyQuotePlatform.Domain.Services;
using LibertyQuotePlatform.Infrastructure.Opa.Models;

namespace LibertyQuotePlatform.Infrastructure.Services;

public class OpaPricingEngine : IPricingEngine
{
    private readonly HttpClient _httpClient;

    public OpaPricingEngine(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<QuoteCalculatedEvent> ExecuteCalculationAsync(CalculateQuoteCommand command)
    {
        decimal vatRate = 0.15m;
        string rulesetVersion = "REGIONAL_FALLBACK_2026";
        string complianceStatus = "FALLBACK_APPLIED";

        try
        {
            var opaPayload = new
            {
                input = new
                {
                    currency = command.TargetCurrency, 
                    amount = command.BaseAmount
                }
            };

            var response = await _httpClient.PostAsJsonAsync("v1/data/insurance/pricing/vat_policy", opaPayload);

            if (response.IsSuccessStatusCode)
            {
                var policyResult = await response.Content.ReadFromJsonAsync<OpaPolicyRespnse>();
                if (policyResult?.Result != null)
                {
                    vatRate = policyResult.Result.VatMultiplier;
                    rulesetVersion = policyResult.Result.RulesetVersion;
                    complianceStatus = "OPA_COMPLIANT_APPROVED";
                }
                
            }
            
        } catch (Exception ex)
        {
            Console.WriteLine($"Error executing calculation: {ex.Message}");
        }

        return PremiumCalculator.Calculate(command, vatRate, rulesetVersion, complianceStatus);
    }
}