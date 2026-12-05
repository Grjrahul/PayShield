using PayShield.Models.DTOs;
using PayShield.Models.Entities;
using PayShield.Models.Enums;

namespace PayShield.Services;

public interface IPaymentService
{
    Task<(IReadOnlyList<TransactionListItemDto> Items, int TotalCount, DashboardMetricsDto Metrics)> GetDashboardAsync(
        TransactionStatus? status,
        PaymentMode? paymentMode,
        string? searchRef,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<TransactionDetailDto?> GetTransactionDetailAsync(int id, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<CustomerWallet> Wallets, IReadOnlyList<Merchant> Merchants)> GetCreateFormLookupsAsync(
        CancellationToken cancellationToken = default);

    Task<PaymentResultDto> ProcessPaymentAsync(
        CreatePaymentRequestDto request,
        CancellationToken cancellationToken = default);
}


