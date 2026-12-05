using Microsoft.EntityFrameworkCore;
using PayShield.Models.Entities;

namespace PayShield.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<CustomerWallet> CustomerWallets => Set<CustomerWallet>();
    public DbSet<Merchant> Merchants => Set<Merchant>();
    public DbSet<AppUser> Users { get; set; } = null!;
    public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Merchant>(entity =>
        {
            entity.ToTable("Merchants");
            entity.HasKey(m => m.Id);

            entity.Property(m => m.MerchantCode).IsRequired().HasMaxLength(50);
            entity.Property(m => m.BusinessName).IsRequired().HasMaxLength(150);
            entity.Property(m => m.Category).IsRequired().HasMaxLength(50);
        });

        modelBuilder.Entity<CustomerWallet>(entity =>
       {
           entity.ToTable("CustomerWallets", t =>
           {
               t.HasCheckConstraint("CK_CustomerWallets_Balance", "[Balance] >= 0");
               t.HasCheckConstraint("CK_CustomerWallets_DailyLimit", "[DailyLimit] >= 0");
           });
           entity.HasKey(c => c.Id);
           entity.Property(c => c.WalletNumber).IsRequired().HasMaxLength(20);
           entity.Property(c => c.HolderName).IsRequired().HasMaxLength(100);
           entity.Property(w => w.Email).IsRequired().HasMaxLength(150);

           entity.Property(c => c.Balance).HasPrecision(18, 2);
           entity.Property(c => c.DailyLimit).HasPrecision(18, 2);

           entity.HasIndex(c => c.WalletNumber).IsUnique();
           entity.HasIndex(c => c.Email).IsUnique();

       });

        modelBuilder.Entity<PaymentTransaction>(entity =>
       {
           entity.ToTable("PaymentTransactions", t =>
           {
               t.HasCheckConstraint("CK_PaymentTransactions_Amount", "[Amount] >= 0");
               t.HasCheckConstraint("CK_PaymentTransactions_RiskScore", "[RiskScore] >= 0");
           });

           entity.HasKey(p => p.Id);

           entity.Property(p => p.TransactionRef).IsRequired().HasMaxLength(30);
           entity.Property(p => p.Amount).HasPrecision(18, 2);
           entity.Property(p => p.Remarks).IsRequired(false).HasMaxLength(500);

           entity.HasOne(p => p.CustomerWallet)
                 .WithMany(c => c.Transactions)
                 .HasForeignKey(p => p.CustomerWalletId)
                 .OnDelete(DeleteBehavior.Restrict);

           entity.HasOne(p => p.Merchant)
                 .WithMany(m => m.Transactions)
               .HasForeignKey(p => p.MerchantId)
               .OnDelete(DeleteBehavior.Restrict);

           entity.HasIndex(p => p.TransactionRef).IsUnique();
           entity.HasIndex(t => new
           {
               t.Status,
               t.PaymentMode,
               t.CreatedAt
           }).HasDatabaseName("IX_PaymentTransactions_Dasboard_Covering").IncludeProperties(t => new
           {
               t.TransactionRef,
               t.Amount,
               t.RiskScore,
               t.MerchantId,
               t.CustomerWalletId
           });

       });
    }
}
