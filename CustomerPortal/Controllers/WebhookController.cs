using CustomerPortal.Core.Interfaces;
using CustomerPortal.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CustomerPortal.Web.Controllers
{
    [ApiController]
    [Route("webhook")]
    public class WebhookController : ControllerBase
    {
        private readonly StripeSettings _settings;
        private readonly IPaymentLinkRepository _linkRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly ILogger<WebhookController> _logger;

        public WebhookController(IOptions<StripeSettings> settings, IPaymentLinkRepository linkRepository,ITransactionRepository transactionRepository , ILogger<WebhookController> logger)
        {
            _settings= settings.Value;
            _linkRepository= linkRepository;
            _transactionRepository= transactionRepository;
            _logger= logger;
        }
        
        [HttpPost]
        public async Task<IActionResult> Handle()
        {
            //Read the raw request body stripe sent us
            var json=await new StreamReader(Request.Body).ReadToEndAsync();

            Stripe.Event stripeEvent;
            try
            {
                stripeEvent = Stripe.EventUtility.ConstructEvent(
                    json, Request.Headers["Stripe-Signature"],
                    _settings.WebhookSecret);
            }
            catch(Stripe.StripeException ex)
            {
                _logger.LogWarning(ex, "Stripe webhook Signature varification failed..");
                return BadRequest();
            }
           

            //Idempotency Check
            var existing = await _transactionRepository.GetByStripeEventIdAsync(stripeEvent.Id);
            if (existing != null)
            {
                _logger.LogInformation("Event {EventId} already processed , skipping", stripeEvent.Id);
                return Ok();
            }
            if(stripeEvent.Type=="checkout.session.completed")
            {
                if(stripeEvent.Data.Object is Stripe.Checkout.Session session)
                {
                    await HandleCheckoutCompleted(session, stripeEvent.Id);

                }
            }
            else
            {
                _logger.LogInformation("Unhandled Stripe event type: {Type}", stripeEvent.Type);
            }

            return Ok();


        }

        private async Task HandleCheckoutCompleted(Stripe.Checkout.Session session , string eventId)
        {
            var stripeLinkId = session.PaymentLinkId;
            if(string.IsNullOrEmpty(stripeLinkId))
            {
                _logger.LogWarning("Checkout session {sessionId} has no Payment Link", session.Id);
                return;
            }

            var link=await _linkRepository.GetByStripeLinkIdAsync(stripeLinkId);
            if(link==null)
            {
                _logger.LogWarning("No matching PaymentLink found for Stripe link{LinkId}", stripeLinkId);
                return;
            }
            var totalPaid = (session.AmountTotal ?? 0) / 100m;
            var transaction = new CustomerPortal.Core.Entities.Transaction
            {
                CustomerId = link.CustomerId,
                PaymentLinkId = link.Id,
                Amount = link.Amount,
                TaxAmount = link.Amount * (link.TaxPercent / 100m),
                ChargeAmount = link.Amount * (link.TransactionChargePercent / 100m),
                TotalAmount = totalPaid,
                Status = CustomerPortal.Core.Entities.TransactionStatus.Succeeded,
                StripeEventId = eventId,
                StripePaymentIntentId = session.PaymentIntentId,
                PaidAt = DateTime.UtcNow

            };

            await _transactionRepository.AddAsync(transaction);

            if(link.Type ==CustomerPortal.Core.Entities.PaymentType.OneTime)
            {
                link.Status = CustomerPortal.Core.Entities.PaymentLinkStatus.Completed;
                await _linkRepository.UpdateAsync(link);
                                  
            }
            _logger.LogInformation("Transaction recorded for customer {CustomerId}, amount {Amount}", link.CustomerId, totalPaid);


        }
    }
}
