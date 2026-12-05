namespace PayShield.Services;

public interface ITransactionReviewService
{
    Task<(bool IsSuccess, string Message)> ApproveTransactionAsync(
        int transactionId,
        string managerName,
        CancellationToken cancellationToken = default);
}
