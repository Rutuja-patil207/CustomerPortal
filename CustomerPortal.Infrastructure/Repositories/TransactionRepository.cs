using CustomerPortal.Core.Entities;
using CustomerPortal.Core.Interfaces;
using CustomerPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerPortal.Infrastructure.Repositories
{
    public  class TransactionRepository :ITransactionRepository
    {
        private readonly AppDbContext _db;

        public TransactionRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Transaction> AddAsync(Transaction transaction)
        {
            _db.Transactions.Add(transaction);
            await _db.SaveChangesAsync();
            return transaction;
        }

        public async Task<Transaction?> GetByStripeEventIdAsync(string stripeEventId)
        {
          return  await _db.Transactions.FirstOrDefaultAsync(t => t.StripeEventId == stripeEventId);

        }

        public async Task<List<Transaction>> GetByCustomerAsync(int customerId, DateTime? from, DateTime? to)
        {
            var query = _db.Transactions
                .Include(t => t.PaymentLink)
                .Where(t => t.CustomerId == customerId);

            if (from.HasValue)
                query = query.Where(t => t.CreatedAt >= from.Value);

            if (to.HasValue)
                query = query.Where(t => t.CreatedAt <= to.Value);

            return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
        }
    }
}
