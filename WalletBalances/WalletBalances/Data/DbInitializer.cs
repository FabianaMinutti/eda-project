using Microsoft.EntityFrameworkCore;
using WalletBalances.Models;

namespace WalletBalances.Data
{
    public static class DbInitializer
    {
        public static readonly Guid AccountId1 = Guid.Parse("0f8fad5b-d9cb-469f-a165-70867728950e");
        public static readonly Guid AccountId2 = Guid.Parse("7c9e6679-7425-40de-944b-e07fc1f90ae7");

        public static void Initialize(AppDbContext context)
        {
            context.Database.Migrate();

            if (context.Balances.Any())
            {
                return; 
            }

            var balances = new Balance[]
            {
                new Balance{AccountId = AccountId1, CurrentBalance = 1000.00m, LastUpdatedAt = DateTime.UtcNow},
                new Balance{AccountId = AccountId2, CurrentBalance = 500.00m, LastUpdatedAt = DateTime.UtcNow},
            };

            foreach (var b in balances)
            {
                context.Balances.Add(b);
            }
            context.SaveChanges();
        }
    }
}