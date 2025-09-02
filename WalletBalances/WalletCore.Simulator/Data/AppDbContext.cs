using Microsoft.EntityFrameworkCore;
using WalletCore.Simulator.Models;

namespace WalletCore.Simulator.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Transaction> Transactions { get; set; }
    }
}