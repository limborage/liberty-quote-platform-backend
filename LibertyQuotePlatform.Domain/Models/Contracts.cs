using System;
using LibertyQuotePlatform.Domain.Interfaces;

namespace LibertyQuotePlatform.Domain.Models;

public record CalculateQuoteCommand(
    decimal BaseAmount,
    string TargetCurrency,
    string CorrelationId,
    string OperatorId
) : ICommandRequest<QuoteCalculatedEvent>;

public record QuoteCalculatedEvent(
    string EventId,
    string CorrelationId,
    string SchemaVersion,
    decimal BaseAmount,
    decimal VatAmount,
    decimal TotalAmount,
    string Currency,
    string AppliedRulesetVersion,
    string ComplianceStatus,
    DateTime Timestamp
);