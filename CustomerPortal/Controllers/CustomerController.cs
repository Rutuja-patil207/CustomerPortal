using CustomerPortal.Core.DTO;
using CustomerPortal.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace CustomerPortal.Web.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;
        private readonly ILogger<CustomerController> _logger;

        public CustomerController(ICustomerService customerService ,ILogger<CustomerController> logger)
        {
            _customerService = customerService;
            _logger = logger;
        }

        //Get All customers
        public async Task<IActionResult> Index()
        {
            var customers=await _customerService.GetAllCustomersAsync();
            return View(customers);
        }
       
        //Create customers
        public  IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCustomerRequest request)
        {
            if (!ModelState.IsValid)
            {
                return View(request);
            }

            try
            {
                await _customerService.CreateCustomerAsync(request);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed To create Customer {Email}", request.Email);
                ModelState.AddModelError("", "Couldn't create the Customer ....Try Again");
                return View(request);
            }
        }
    }
}
