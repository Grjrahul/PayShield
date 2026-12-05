using Microsoft.EntityFrameworkCore;
using PayShield.Data;
using PayShield.Models.Entities;
using PayShield.Models.Enums;

namespace PayShield.Services;

public class TransactionReviewService : ITransactionReviewService
{
    private readonly AppDbContext _db;

    public TransactionReviewService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(bool IsSuccess, string Message)> ApproveTransactionAsync(
        int transactionId,
        string managerName,
        CancellationToken cancellationToken = default)
    {
        await using var dbTransaction = await _db.Database.BeginTransactionAsync(cancellationToken);

        var txn = await _db.Set<PaymentTransaction>()
            .FirstOrDefaultAsync(t => t.Id == transactionId, cancellationToken);

        if (txn == null)
            return (false, "Transaction record not found.");

        if (txn.Status == TransactionStatus.Success)
            return (false, "This transaction is already marked as Success.");

        // Blocked transactions did not deduct wallet balance earlier, so deduct now
        if (txn.Status == TransactionStatus.Blocked)
        {
            var wallet = await _db.Set<CustomerWallet>()
                .FirstOrDefaultAsync(w => w.Id == txn.CustomerWalletId, cancellationToken);

            if (wallet == null)
                return (false, "Associated customer wallet not found.");

            if (wallet.Balance < txn.Amount)
                return (false, $"Cannot override: Wallet {wallet.WalletNumber} has insufficient balance (₹{wallet.Balance:N2}).");

            wallet.Balance -= txn.Amount;
        }

        txn.Status = TransactionStatus.Success;
        var auditStamp = $"[Approved by Manager {managerName} at {DateTime.UtcNow:dd MMM yyyy HH:mm} UTC]";
        txn.Remarks = string.IsNullOrWhiteSpace(txn.Remarks)
            ? auditStamp
            : $"{txn.Remarks} | {auditStamp}";

        await _db.SaveChangesAsync(cancellationToken);
        await dbTransaction.CommitAsync(cancellationToken);

        return (true, $"Transaction {txn.TransactionRef} has been approved by Manager ({managerName}).");
    }
}
