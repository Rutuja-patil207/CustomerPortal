using CustomerPortal.Core.DTO;
using System.Linq;
using CustomerPortal.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace CustomerPortal.Web.Controllers
{
    public class TransactionController : Controller
    {
        private readonly ITransactionService _transactionService;
        private readonly ICustomerService _customerService;

        public TransactionController(ITransactionService transactionService, ICustomerService customerService)
        {
            _customerService = customerService;
            _transactionService = transactionService;
        }
        
        public async Task<IActionResult> Index(int customerId ,DateTime? from ,DateTime? to)
        {
            var Customers=await _customerService.GetAllCustomersAsync();
           ViewBag.Customer= Customers.FirstOrDefault(c=>c.Id==customerId);
            ViewBag.From= from;
            ViewBag.To= to;

            var transactions = await _transactionService.GetTransactionsAsync(new TransactionfilterRequest
            {
                CustomerId=customerId,
                Fromdate=from,
                ToDate=to
            });
            return View(transactions);
        }

    }
}
