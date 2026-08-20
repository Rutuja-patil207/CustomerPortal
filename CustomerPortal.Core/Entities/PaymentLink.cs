using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CustomerPortal.Core.Entities
{
    public enum PaymentType
    {
        OneTime,
        Recurring
    }
    public enum RecurringInterval
    {
        None,
        Weekly,
        Monthly,
        Yearly
    }
    public enum PaymentLinkStatus
    {
        Active ,
        Expired,
        Completed
    }
    public class PaymentLink
    {
        public int Id { get; set; }
        //foreign key
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public decimal Amount { get; set; }
        public decimal TaxPercent { get; set; }
        public decimal TransactionChargePercent {  get; set; }
        public PaymentType Type { get; set; }

        public RecurringInterval Interval { get; set; } = RecurringInterval.None;
        public DateTime? ExpiresAt {  get; set; }

        // Stripe identifiers returned when the link is created
        public string? StripePaymentLinkId { get; set; }
        public string? StripeLinkUrl { get; set; }
        public string? StripePriceId { get; set; }

        public PaymentLinkStatus Status { get; set; } = PaymentLinkStatus.Active;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<Transaction> Transactions { get; set; }=new List<Transaction>();


    }
}
