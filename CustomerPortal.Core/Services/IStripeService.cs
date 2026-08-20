using CustomerPortal.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerPortal.Core.Services
{
    public interface IStripeService
    {
        Task<string> CreateOrGetStripeCustomerAsync(Customer customer);
        Task<(string paymentLinkId, string url, string? priceId)> CreatePaymentLinkAsync(
           string stripeCustomerId,
           decimal totalAmount,
           PaymentType type,
           RecurringInterval interval,
           DateTime? expiresAt);
    }
}
