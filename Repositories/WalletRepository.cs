using Microsoft.EntityFrameworkCore;
using PayShield.Data;
using PayShield.Models.Entities;
using PayShield.Models.Enums;

namespace PayShield.Repositories;

public class WalletRepository : IWalletRepository
{
    private readonly AppDbContext _context;

    public WalletRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CustomerWallet>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return await _context.CustomerWallets
            .AsNoTracking()
            .Where(w => w.Status == WalletStatus.Active)
            .OrderBy(w => w.WalletNumber)
            .Take(100)
            .ToListAsync(cancellationToken);
    }

    public async Task<CustomerWallet?> GetByIdForUpdateAsync(int id, CancellationToken cancellationToken = default)
    {
       
        return await _context.CustomerWallets
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
    }
}