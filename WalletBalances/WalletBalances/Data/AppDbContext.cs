using Microsoft.EntityFrameworkCore;
using WalletBalances.Models;

namespace WalletBalances.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Balance> Balances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Balance>()
                .Property(b => b.CurrentBalance)
                .HasPrecision(18, 2);
        }
    }
}