using CustomerPortal.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CustomerPortal.Core.Interfaces
{
    public interface ITransactionRepository
    {
        Task<Transaction> AddAsync(Transaction transaction);
        Task<Transaction?> GetByStripeEventIdAsync(string stripeEventId);
        Task<List<Transaction>> GetByCustomerAsync(int customerId , DateTime? from , DateTime? to );
    }
}
