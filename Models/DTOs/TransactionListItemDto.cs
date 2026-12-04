using PayShield.Models.Enums;

namespace PayShield.Models.DTOs;

public record TransactionListItemDto
{
    public int Id { get; init; }
    public string TransactionRef { get; init; } = string.Empty;
    public string WalletNumber { get; init; } = string.Empty;
    public string MerchantName { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public PaymentMode PaymentMode { get; init; }
    public TransactionStatus Status { get; init; }
    public int RiskScore { get; init; }
    public DateTime CreatedAt { get; init; }
}

