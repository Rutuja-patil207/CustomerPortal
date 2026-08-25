using CustomerPortal.Core.DTO;
using CustomerPortal.Core.Entities;
using CustomerPortal.Core.Interfaces;
using CustomerPortal.Core.Services;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerPortal.Infrastructure.AppServices
{
    public  class PaymentService:IPaymentService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IPaymentLinkRepository _paymentLinkRepository;
        private readonly IStripeService _stripeService;


        public PaymentService(ICustomerRepository customerRepository, IPaymentLinkRepository paymentLinkRepository, IStripeService stripeService)
        {
            _customerRepository = customerRepository;
            _paymentLinkRepository = paymentLinkRepository;
            _stripeService = stripeService;
        }

        public async Task<PaymentLinkResult> CreatePaymentLinkAsync(CreatePaymentLinkRequest request)
        {
            //make sure customer actually exists
            var Customer = await _customerRepository.GetByIdAsync(request.CustomerId)
                ?? throw new InvalidOperationException("Customer Not Found");

            if(request.Amount <=0)
            {
                throw new ArgumentException("Amount must be greater than Zero..");
            }

            //to check they are registerd with stripe 
            var stripeCustomerId = await _stripeService.CreateOrGetStripeCustomerAsync(Customer);

            //The tax/charge math
            var taxAmount = request.Amount * (request.TaxPercent / 100m); //m means decimal
            var chargeAmount=request.Amount *(request.TransactionChargePercent / 100m);
            var totalAmount = request.Amount + taxAmount + chargeAmount;

            //Only one-time links get a hard expiry ,recurring links stay active until cancelled

            var expiresAt = request.Type == PaymentType.OneTime 
                ? DateTime.UtcNow.AddHours(request.ExpiresInHours)
                : (DateTime?)null;

            //create the actual link on sripe
            var(stripeLinkId , url, priceId)=await _stripeService.CreatePaymentLinkAsync(
                stripeCustomerId ,totalAmount, request.Type ,request.Interval, expiresAt);

            //save link record
            var link = new PaymentLink
            {
                CustomerId = Customer.Id,
                Amount = request.Amount,
                TaxPercent = request.TaxPercent,
                TransactionChargePercent = request.TransactionChargePercent,
                Type = request.Type,
                Interval = request.Interval,
                ExpiresAt = expiresAt,
                StripePaymentLinkId = stripeLinkId,
                StripeLinkUrl = url,
                StripePriceId = priceId,
                Status = PaymentLinkStatus.Active
            };

            await _paymentLinkRepository.AddAsync(link);

            //return the Ui needs to know
            return new PaymentLinkResult
            {
                PaymentLinkId = link.Id,
                CheckoutUrl = url,
                ExpiresAt = expiresAt
            };
        }
    }
}
