using CustomerPortal.Core.DTO;
using CustomerPortal.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace CustomerPortal.Web.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly IPaymentService _paymentService;
        private readonly ICustomerService _customerService;
        private readonly ILogger<PaymentsController> _logger;

        public PaymentsController(IPaymentService paymentService, ICustomerService customerService, ILogger<PaymentsController> logger)
        {
            _paymentService = paymentService;
            _customerService = customerService;
            _logger = logger;
        }


        //Get /Payment /Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Customers = await _customerService.GetAllCustomersAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePaymentLinkRequest request)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Customers=await _customerService.GetAllCustomersAsync();
                return View(request);
            }

            try
            {
                var result = await _paymentService.CreatePaymentLinkAsync(request);
                //show the link to customer rather than redirecting to other
                return View("LinkCreated", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create Payment link for customer {CustomerId} ", request.CustomerId);
                ModelState.AddModelError("", "Couldn't generate the payment link ...try Again");
                ViewBag.Customers=await _customerService.GetAllCustomersAsync();
                return View(request);


            }
        }
    }
}
