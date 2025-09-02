using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WalletBalances.Models
{
    public class Balance
    {
        [Key]
        public Guid AccountId { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal CurrentBalance { get; set; }
        public DateTime LastUpdatedAt { get; set; }
    }
}