using PayShield.Models.Entities;
using PayShield.Models.Enums;

namespace PayShield.Repositories;

public interface IWalletRepository
{
    Task<IReadOnlyList<CustomerWallet>> GetActiveAsync(CancellationToken cancellationToken = default);
    Task<CustomerWallet?> GetByIdForUpdateAsync(int id, CancellationToken cancellationToken = default);
}