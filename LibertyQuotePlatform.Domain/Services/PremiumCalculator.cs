using System;
using LibertyQuotePlatform.Domain.Models;

namespace LibertyQuotePlatform.Domain.Services;

public static class PremiumCalculator
{
    public static QuoteCalculatedEvent Calculate(
        CalculateQuoteCommand command,
        decimal VatMultiplier,
        string rulesetVersion,
        string complianceStatus
    )
    {
        decimal vatAmount = Math.Round(command.BaseAmount * VatMultiplier, 2);
        decimal totalAmount = command.BaseAmount + vatAmount;

        return new QuoteCalculatedEvent(
            EventId: Guid.NewGuid().ToString(),
            CorrelationId: command.CorrelationId,
            SchemaVersion: "1.0.4",
            BaseAmount: command.BaseAmount,
            VatAmount: vatAmount,
            TotalAmount: totalAmount,
            Currency: command.TargetCurrency,
            AppliedRulesetVersion: rulesetVersion,
            ComplianceStatus: complianceStatus,
            Timestamp: DateTime.UtcNow
        );
    }
}