using PayShield.Models.DTOs;
using PayShield.Models.Entities;
using PayShield.Models.Enums;

namespace PayShield.Repositories;

public interface IPaymentTransactionRepository
{
    Task<(IReadOnlyList<TransactionListItemDto> Items, int TotalCount)> GetPagedDashboardAsync(
        TransactionStatus? status,
        PaymentMode? paymentMode,
        string? searchRef,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<DashboardMetricsDto> GetMetricsAsync(CancellationToken cancellationToken = default);

    Task<TransactionDetailDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task AddAsync(PaymentTransaction transaction, CancellationToken cancellationToken = default);
}

