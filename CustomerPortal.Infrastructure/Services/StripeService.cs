using CustomerPortal.Core.Services;
using CustomerPortal.Core.Entities;
using Microsoft.Extensions.Options;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerPortal.Infrastructure.Services
{
    public class StripeService :IStripeService
    {
        private readonly StripeSettings _settings;

        public StripeService(IOptions<StripeSettings> options)
        {
            _settings=options.Value;
            StripeConfiguration.ApiKey = _settings.SecretKey;
        }

        public async Task<string> CreateOrGetStripeCustomerAsync(Core.Entities.Customer customer)
        {
            //If we already have customer  , it does not create duplicate
            if(!string.IsNullOrEmpty(customer.StripeCustomerId))
            {
                return customer.StripeCustomerId;
            }

            //To create new customer
            var service = new Stripe.CustomerService();
            var created = await service.CreateAsync(new CustomerCreateOptions
            {
                Name = customer.Name,
                Email = customer.Email,
                Phone = customer.Phone
            });

            return created.Id;
        }

        public async Task<(string paymentLinkId ,string url,string? priceId)> CreatePaymentLinkAsync(
            string stripeCustomerId,
           decimal totalAmount,
           PaymentType type,
           RecurringInterval interval,
           DateTime? expiresAt)
        {
            //unit conversion in smallest currency
            var unitAmount = (long)(totalAmount * 100);

            //createing product
            var productService = new Stripe.ProductService();
            var product = await productService.CreateAsync(new ProductCreateOptions
            {
                Name = $"Payment -{DateTime.UtcNow:yyyy-MM-dd HH:mm}"
            });


            //create price
            var priceOptions = new PriceCreateOptions
            {
                Product = product.Id,
                UnitAmount = unitAmount,
                Currency = "usd"
            };

            if(type ==PaymentType.Recurring)
            {
                priceOptions.Recurring = new PriceRecurringOptions
                {
                    Interval = interval switch
                    {
                        RecurringInterval.Weekly => "week",
                        RecurringInterval.Monthly => "month",
                        RecurringInterval.Yearly => "year",
                        _=> "month"
                    }
                };
            }

            var priceService=new Stripe.PriceService();
            var price=await priceService.CreateAsync(priceOptions);

            //create the payment link
            var linkOptions = new PaymentLinkCreateOptions
            {
                LineItems = new List<PaymentLinkLineItemOptions>
                {
                    new PaymentLinkLineItemOptions{Price=price.Id,Quantity=1},
                }
            };
            var linkService = new Stripe.PaymentLinkService();
            var link = await linkService.CreateAsync(linkOptions);
            return (link.Id, link.Url, price.Id);
        }

        // NOTE: To cap a one-time link to a single completed checkout (so it can't be reused),
        // check IntelliSense on `linkOptions.Restrictions` — the exact property/class names for
        // this can shift between Stripe.net versions. If red-squiggled, hover/autocomplete to find
        // the current v52 equivalent, or we can look it up together.
    }
}
