namespace LibertyQuotePlatform.Infrastructure.Opa.Models;

public class OpaResult
{
    public decimal VatMultiplier { get; set; }
    public string RulesetVersion { get; set; } = string.Empty;
}