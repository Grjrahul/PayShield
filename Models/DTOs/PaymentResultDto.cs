using PayShield.Models.Enums;

namespace PayShield.Models.DTOs;

public record PaymentResultDto
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; } = string.Empty;
    public string? TransactionRef { get; init; }
    public TransactionStatus? Status { get; init; }
    public int? RiskScore { get; init; }
}