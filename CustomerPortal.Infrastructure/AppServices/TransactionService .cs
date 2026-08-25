using CustomerPortal.Core.DTO;
using CustomerPortal.Core.Entities;
using CustomerPortal.Core.Interfaces;
using CustomerPortal.Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerPortal.Infrastructure.AppServices
{
    public class TransactionService :ITransactionService
    {
        private readonly ITransactionRepository _transactionRepository;

        public TransactionService(ITransactionRepository transactionRepository)
        {
            _transactionRepository = transactionRepository;
        }

        public Task<List<Transaction>> GetTransactionsAsync(TransactionfilterRequest filter)
        {
            return _transactionRepository.GetByCustomerAsync(filter.CustomerId, filter.Fromdate, filter.ToDate);
        }
    }
}
