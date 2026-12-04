using PayShield.Models.Enums;

namespace PayShield.Models.DTOs;

public record TransactionDetailDto
{
    public int Id { get; init; }
    public string TransactionRef { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public PaymentMode PaymentMode { get; init; }
    public TransactionStatus Status { get; init; }
    public int RiskScore { get; init; }
    public string? Remarks { get; init; }
    public DateTime CreatedAt { get; init; }

    // Wallet Context
    public string WalletNumber { get; init; } = string.Empty;
    public string HolderName { get; init; } = string.Empty;

    // Merchant Context
    public string MerchantCode { get; init; } = string.Empty;
    public string BusinessName { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public MerchantRiskTier MerchantRiskTier { get; init; }
}