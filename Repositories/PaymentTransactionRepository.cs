using Microsoft.EntityFrameworkCore;
using PayShield.Data;
using PayShield.Models.DTOs;
using PayShield.Models.Entities;
using PayShield.Models.Enums;

namespace PayShield.Repositories;

public class PaymentTransactionRepository : IPaymentTransactionRepository
{
    private readonly AppDbContext _context;

    public PaymentTransactionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<(IReadOnlyList<TransactionListItemDto> Items, int TotalCount)> GetPagedDashboardAsync(
        TransactionStatus? status,
        PaymentMode? paymentMode,
        string? searchRef,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.PaymentTransactions.AsNoTracking();

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        if (paymentMode.HasValue)
            query = query.Where(t => t.PaymentMode == paymentMode.Value);

        if (!string.IsNullOrWhiteSpace(searchRef))
        {
            var term = searchRef.Trim();
            query = query.Where(t => t.TransactionRef.StartsWith(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TransactionListItemDto
            {
                Id = t.Id,
                TransactionRef = t.TransactionRef,
                WalletNumber = t.CustomerWallet!.WalletNumber,
                MerchantName = t.Merchant!.BusinessName,
                Amount = t.Amount,
                PaymentMode = t.PaymentMode,
                Status = t.Status,
                RiskScore = t.RiskScore,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<DashboardMetricsDto> GetMetricsAsync(CancellationToken cancellationToken = default)
    {
        var metrics = await _context.PaymentTransactions
            .AsNoTracking()
            .GroupBy(_ => 1)
            .Select(g => new DashboardMetricsDto
            {
                TotalTransactions = g.Count(),
                TotalVolume = g.Sum(t => t.Amount),
                FlaggedCount = g.Count(t => t.Status == TransactionStatus.Flagged),
                BlockedCount = g.Count(t => t.Status == TransactionStatus.Blocked),
                AverageRiskScore = g.Average(t => (double)t.RiskScore)
            })
            .FirstOrDefaultAsync(cancellationToken);

        return metrics ?? new DashboardMetricsDto();
    }

    public async Task<TransactionDetailDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
#pragma warning disable CS8602 // Dereference of a possibly null reference.

        return await _context.PaymentTransactions
            .AsNoTracking()
            .Where(t => t.Id == id)
            .Select(t => new TransactionDetailDto
            {
                Id = t.Id,
                TransactionRef = t.TransactionRef,
                Amount = t.Amount,
                PaymentMode = t.PaymentMode,
                Status = t.Status,
                RiskScore = t.RiskScore,
                Remarks = t.Remarks,
                CreatedAt = t.CreatedAt,
                WalletNumber = t.CustomerWallet.WalletNumber,
                HolderName = t.CustomerWallet.HolderName,
                MerchantCode = t.Merchant.MerchantCode,
                BusinessName = t.Merchant.BusinessName,
                Category = t.Merchant.Category,
                MerchantRiskTier = t.Merchant.RiskTier
            })
            .FirstOrDefaultAsync(cancellationToken);
#pragma warning restore CS8602 // Dereference of a possibly null reference.

    }

    public async Task AddAsync(PaymentTransaction transaction, CancellationToken cancellationToken = default)
    {
        await _context.PaymentTransactions.AddAsync(transaction, cancellationToken);
    }
}
