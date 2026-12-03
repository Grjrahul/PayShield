using PayShield.Models.Enums;

namespace PayShield.Models.Entities;

public class CustomerWallet
{
    public int Id { get; set; }
    public string WalletNumber { get; set; } = string.Empty;
    public string HolderName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public decimal DailyLimit { get; set; } = 100000m;
    public WalletStatus Status { get; set; } = WalletStatus.Active;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<PaymentTransaction> Transactions { get; set; } = new List<PaymentTransaction>();
}
