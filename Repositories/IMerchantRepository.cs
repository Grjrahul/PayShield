using PayShield.Models.Entities;

namespace PayShield.Repositories;

public interface IMerchantRepository
{
    Task<IReadOnlyList<Merchant>> GetActiveAsync(CancellationToken cancellationToken = default);
    Task<Merchant?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}