using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WalletCore.Simulator.Models
{
    public class Transaction
    {
        [Key]
        public Guid Id { get; set; }
        public Guid AccountIdFrom { get; set; }
        public Guid AccountIdTo { get; set; }
        public decimal Amount { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class BalanceUpdatedEvent
    {
        [JsonPropertyName("account_id")]
        public Guid AccountId { get; set; }

        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }
    }
}