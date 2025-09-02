using Microsoft.AspNetCore.Mvc;
using WalletCore.Simulator.Data;
using WalletCore.Simulator.Kafka;
using WalletCore.Simulator.Models;

namespace WalletCore.Simulator.Controllers
{
    public record CreateTransactionDto(Guid AccountIdFrom, Guid AccountIdTo, decimal Amount);

    [ApiController]
    [Route("[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly KafkaProducer _producer;

        public TransactionsController(AppDbContext context, KafkaProducer producer)
        {
            _context = context;
            _producer = producer;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTransaction([FromBody] CreateTransactionDto dto)
        {
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                AccountIdFrom = dto.AccountIdFrom,
                AccountIdTo = dto.AccountIdTo,
                Amount = dto.Amount,
                Timestamp = DateTime.UtcNow
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            var debitEvent = new BalanceUpdatedEvent { AccountId = dto.AccountIdFrom, Amount = -dto.Amount };
            await _producer.ProduceAsync(debitEvent);

            var creditEvent = new BalanceUpdatedEvent { AccountId = dto.AccountIdTo, Amount = dto.Amount };
            await _producer.ProduceAsync(creditEvent);

            return CreatedAtAction(nameof(CreateTransaction), new { id = transaction.Id }, transaction);
        }
    }
}