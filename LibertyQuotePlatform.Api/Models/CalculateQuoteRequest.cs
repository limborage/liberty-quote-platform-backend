using System.ComponentModel.DataAnnotations;

namespace LibertyQuotePlatform.Api.Models;

public record CalculateQuoteRequest
{
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Base amount must be greater than zero.")]
    public decimal BaseAmount { get; init; }
    
    [Required]
    [StringLength(3, MinimumLength = 3, ErrorMessage = "Target currency must be a valid 3-letter ISO code.")]
    public string TargetCurrency { get; init; } = "ZAR";
    
    public string CorrelationId { get; init; } = string.Empty;
    public string OperatorId { get; init; } = "EMP-UNKNOWN";
};