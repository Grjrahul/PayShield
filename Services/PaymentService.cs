using PayShield.Data;
using PayShield.Models.DTOs;
using PayShield.Models.Entities;
using PayShield.Models.Enums;
using PayShield.Repositories;

namespace PayShield.Services;

public class PaymentService : IPaymentService
{
    private readonly AppDbContext _context;
    private readonly IWalletRepository _walletRepository;
    private readonly IMerchantRepository _merchantRepository;
    private readonly IPaymentTransactionRepository _transactionRepository;

    public PaymentService(
        AppDbContext context,
        IWalletRepository walletRepository,
        IMerchantRepository merchantRepository,
        IPaymentTransactionRepository transactionRepository)
    {
        _context = context;
        _walletRepository = walletRepository;
        _merchantRepository = merchantRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task<(IReadOnlyList<TransactionListItemDto> Items, int TotalCount, DashboardMetricsDto Metrics)> GetDashboardAsync(
        TransactionStatus? status,
        PaymentMode? paymentMode,
        string? searchRef,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var safePage = page < 1 ? 1 : page;
        var safePageSize = Math.Clamp(pageSize, 10, 100);

        var (items, totalCount) = await _transactionRepository.GetPagedDashboardAsync(
            status, paymentMode, searchRef, safePage, safePageSize, cancellationToken);

        var metrics = await _transactionRepository.GetMetricsAsync(cancellationToken);

        return (items, totalCount, metrics);
    }

    public async Task<TransactionDetailDto?> GetTransactionDetailAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return null;

        return await _transactionRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<(IReadOnlyList<CustomerWallet> Wallets, IReadOnlyList<Merchant> Merchants)> GetCreateFormLookupsAsync(
        CancellationToken cancellationToken = default)
    {
        var wallets = await _walletRepository.GetActiveAsync(cancellationToken);
        var merchants = await _merchantRepository.GetActiveAsync(cancellationToken);

        return (wallets, merchants);
    }

    public async Task<PaymentResultDto> ProcessPaymentAsync(
        CreatePaymentRequestDto request,
        CancellationToken cancellationToken = default)
    {
        if (request.Amount <= 0)
            return new PaymentResultDto { IsSuccess = false, Message = "Payment amount must be greater than zero." };

        var merchant = await _merchantRepository.GetByIdAsync(request.MerchantId, cancellationToken);
        if (merchant is null || !merchant.IsActive)
            return new PaymentResultDto { IsSuccess = false, Message = "Selected merchant is invalid or inactive." };

        var wallet = await _walletRepository.GetByIdForUpdateAsync(request.CustomerWalletId, cancellationToken);
        if (wallet is null || wallet.Status != WalletStatus.Active)
            return new PaymentResultDto { IsSuccess = false, Message = "Customer wallet is invalid or not active." };

        if (request.Amount > wallet.DailyLimit)
            return new PaymentResultDto { IsSuccess = false, Message = $"Amount exceeds wallet daily limit of {wallet.DailyLimit:C}." };

        if (wallet.Balance < request.Amount)
            return new PaymentResultDto { IsSuccess = false, Message = "Insufficient wallet balance." };

        var (riskScore, status, remarks) = EvaluateFraudRisk(
            request.Amount, request.PaymentMode, merchant.RiskTier, wallet.DailyLimit);

        var transactionRef = $"TXN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";

        var transaction = new PaymentTransaction
        {
            TransactionRef = transactionRef,
            CustomerWalletId = wallet.Id,
            MerchantId = merchant.Id,
            Amount = request.Amount,
            PaymentMode = request.PaymentMode,
            Status = status,
            RiskScore = riskScore,
            Remarks = remarks,
            CreatedAt = DateTime.UtcNow
        };

        await using var dbTransaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            if (status != TransactionStatus.Blocked)
            {
                wallet.Balance -= request.Amount;
            }

            await _transactionRepository.AddAsync(transaction, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            await dbTransaction.CommitAsync(cancellationToken);

            var outcomeMessage = status switch
            {
                TransactionStatus.Blocked => $"Payment BLOCKED by Fraud Engine (Risk Score: {riskScore}/100). No funds deducted.",
                TransactionStatus.Flagged => $"Payment processed and FLAGGED for analyst review (Risk Score: {riskScore}/100).",
                _ => $"Payment completed successfully (Risk Score: {riskScore}/100)."
            };

            return new PaymentResultDto
            {
                IsSuccess = true,
                Message = outcomeMessage,
                TransactionRef = transactionRef,
                Status = status,
                RiskScore = riskScore
            };
        }
        catch
        {
            await dbTransaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static (int RiskScore, TransactionStatus Status, string? Remarks) EvaluateFraudRisk(
        decimal amount,
        PaymentMode paymentMode,
        MerchantRiskTier merchantRiskTier,
        decimal dailyLimit)
    {
        int score = 10;
        var reasons = new List<string>();

        if (merchantRiskTier == MerchantRiskTier.High)
        {
            score += 35;
            reasons.Add("High-risk merchant tier");
        }
        else if (merchantRiskTier == MerchantRiskTier.Medium)
        {
            score += 15;
            reasons.Add("Medium-risk merchant tier");
        }

        if (amount >= 50_000m)
        {
            score += 35;
            reasons.Add("High-value transaction (>= 50,000)");
        }
        else if (dailyLimit > 0 && amount >= dailyLimit * 0.80m)
        {
            score += 20;
            reasons.Add("Exceeds 80% of daily wallet limit");
        }

        if (paymentMode == PaymentMode.Card && amount >= 25_000m)
        {
            score += 15;
            reasons.Add("High-value card payment");
        }

        score = Math.Clamp(score, 0, 100);

        if (score >= 80)
            return (score, TransactionStatus.Blocked, $"Auto-blocked: {string.Join("; ", reasons)}");

        if (score >= 50)
            return (score, TransactionStatus.Flagged, $"Flagged for review: {string.Join("; ", reasons)}");

        return (score, TransactionStatus.Success, reasons.Count > 0 ? string.Join("; ", reasons) : null);
    }
}