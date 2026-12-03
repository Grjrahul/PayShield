using PayShield.Models.Enums;

namespace PayShield.Models.Entities;

public class PaymentTransaction
{
    public int Id { get; set; }
    public string TransactionRef { get; set; } = string.Empty;
    public int CustomerWalletId { get; set; }
    public int MerchantId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMode PaymentMode { get; set; } = PaymentMode.UPI;
    public TransactionStatus Status { get; set; } = TransactionStatus.Success;
    public int RiskScore { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public CustomerWallet? CustomerWallet { get; set; }
    public Merchant? Merchant { get; set; }
}
