using CustomerPortal.Core.DTO;
using CustomerPortal.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerPortal.Core.Services
{
    public interface ITransactionService
    {
        Task<List<Transaction>> GetTransactionsAsync(TransactionfilterRequest filter);
    }
}
