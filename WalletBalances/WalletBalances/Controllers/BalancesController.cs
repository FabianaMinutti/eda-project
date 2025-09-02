using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WalletBalances.Data;

namespace WalletBalances.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BalancesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BalancesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{account_id}")]
        public async Task<IActionResult> GetBalance(Guid account_id)
        {
            var balance = await _context.Balances.AsNoTracking()
                                       .FirstOrDefaultAsync(b => b.AccountId == account_id);

            if (balance == null)
            {
                return NotFound(new { message = "Account not found" });
            }

            return Ok(balance);
        }
    }
}