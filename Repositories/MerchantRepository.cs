using Microsoft.EntityFrameworkCore;
using PayShield.Data;
using PayShield.Models.Entities;

namespace PayShield.Repositories;

public class MerchantRepository : IMerchantRepository
{
    private readonly AppDbContext _context;

    public MerchantRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Merchant>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Merchants
            .Where(m => m.IsActive)
            .OrderBy(m => m.BusinessName)
            .ToListAsync(cancellationToken);
    }

    public async Task<Merchant?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Merchants
        .AsNoTracking()
        .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }
}
