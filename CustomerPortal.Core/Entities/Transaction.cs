using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerPortal.Core.Entities
{
    public enum TransactionStatus
    {
        Pending,
        Succeeded,
        Failed
        
    }
    public class Transaction
    {
        public int Id { get; set; }
        //foreign key of customer
        public int CustomerId {  get; set; }
        public Customer? Customer { get; set; }

        //foreign key of PaymentLink
        public int PaymentLinkId { get; set; }
        public PaymentLink? PaymentLink { get; set; }

        public decimal Amount {  get; set; }
        public decimal TaxAmount {  get; set; }
        public decimal ChargeAmount {  get; set; }
        public decimal TotalAmount { get; set; }

        public TransactionStatus Status { get; set; } = TransactionStatus.Pending;

        //to store Event/Session/Paymentintent and webhook details 
        public string? StripeEventId { get; set; }
        public string ? StripePaymentIntentId { get; set; }

        //date
        public DateTime? PaidAt {  get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


    }
}
