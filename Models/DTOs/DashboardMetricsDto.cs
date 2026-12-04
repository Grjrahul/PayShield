namespace PayShield.Models.DTOs;

public record DashboardMetricsDto
{
    public int TotalTransactions { get; init; }
    public decimal TotalVolume { get; init; }
    public int FlaggedCount { get; init; }
    public int BlockedCount { get; init; }
    public double AverageRiskScore { get; init; }
}