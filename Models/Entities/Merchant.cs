using PayShield.Models.Enums;

namespace PayShield.Models.Entities;

public class Merchant
{
    public int Id { get; set; }
    public string MerchantCode { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public MerchantRiskTier RiskTier { get; set; } = MerchantRiskTier.Low;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<PaymentTransaction> Transactions { get; set; } = new List<PaymentTransaction>();
}
