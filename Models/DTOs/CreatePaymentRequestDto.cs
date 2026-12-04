using PayShield.Models.Enums;

namespace PayShield.Models.DTOs;

public class CreatePaymentRequestDto
{
    public int CustomerWalletId { get; set; }
    public int MerchantId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMode PaymentMode { get; set; } = PaymentMode.UPI;
}