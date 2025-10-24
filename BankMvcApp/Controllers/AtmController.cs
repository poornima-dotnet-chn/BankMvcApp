using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BankMvcApp.Data;
using BankMvcApp.Models;

namespace BankMvcApp.Controllers
{
    public class AtmController : Controller
    {
        private readonly AppDbContext _context;
        public AtmController(AppDbContext context) => _context = context;

        // GET: Atm/Index (search customer by account no or id)
        public IActionResult Index() => View();

        // GET: Atm/Deposit/5
        public async Task<IActionResult> Deposit(int? id)
        {
            if (id == null) return NotFound();
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == id);
            if (customer == null) return NotFound();
            return View(new DepositWithdrawViewModel { CustomerId = customer.Id, CustomerName = customer.Name });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Deposit(DepositWithdrawViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Use a DB transaction to ensure atomicity
            using var dbTransaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == model.CustomerId);
                if (customer == null) return NotFound();

                customer.Balance += model.Amount;

                var tx = new AccountTransaction
                {
                    CustomerId = customer.Id,
                    Amount = model.Amount,
                    Type = TransactionType.Deposit,
                    Date = DateTime.UtcNow,
                    Remarks = model.Remarks
                };
                _context.Transactions.Add(tx);
                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return RedirectToAction("Details", "Customers", new { id = customer.Id });
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                ModelState.AddModelError("", "An error occurred during deposit.");
                return View(model);
            }
        }

        // GET: Atm/Withdraw/5
        public async Task<IActionResult> Withdraw(int? id)
        {
            if (id == null) return NotFound();
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == id);
            if (customer == null) return NotFound();
            return View(new DepositWithdrawViewModel { CustomerId = customer.Id, CustomerName = customer.Name });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Withdraw(DepositWithdrawViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            using var dbTransaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == model.CustomerId);
                if (customer == null) return NotFound();

                // Validate sufficient balance
                if (customer.Balance < model.Amount)
                {
                    ModelState.AddModelError("", "Insufficient balance.");
                    return View(model);
                }

                customer.Balance -= model.Amount;

                var tx = new AccountTransaction
                {
                    CustomerId = customer.Id,
                    Amount = model.Amount,
                    Type = TransactionType.Withdraw,
                    Date = DateTime.UtcNow,
                    Remarks = model.Remarks
                };
                _context.Transactions.Add(tx);
                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return RedirectToAction("Details", "Customers", new { id = customer.Id });
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                ModelState.AddModelError("", "An error occurred during withdrawal.");
                return View(model);
            }
        }

        // GET: Atm/Balance/5
        public async Task<IActionResult> Balance(int? id)
        {
            if (id == null) return NotFound();
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Id == id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        // GET: Atm/MiniStatement/5
        public async Task<IActionResult> MiniStatement(int? id)
        {
            if (id == null) return NotFound();
            // last 10 transactions using async LINQ
            var transactions = await _context.Transactions
                .Where(t => t.CustomerId == id)
                .OrderByDescending(t => t.Date)
                .Take(10)
                .ToListAsync();

            ViewBag.Customer = await _context.Customers
                .Where(c => c.Id == id)
                .Select(c => new { c.Id, c.Name, c.AccountNumber })
                .FirstOrDefaultAsync();

            return View(transactions);
        }
    }
}
