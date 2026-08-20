using CustomerPortal.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerPortal.Core.DTO
{
    public class CreatePaymentLinkRequest
    {
        public int CustomerId { get; set; }
        public decimal Amount {  get; set; }
        public decimal TaxPercent {  get; set; }
        public decimal TransactionChargePercent { get; set; } = 3;
        public PaymentType Type {  get; set; }
        public RecurringInterval Interval { get; set; }=RecurringInterval.None;
        public int ExpiresInHours { get; set; } = 24;
    }

    public class PaymentLinkResult
    {
        public int PaymentLinkId { get; set; }
        public string CheckoutUrl { get; set; } = string.Empty;
        public DateTime? ExpiresAt { get; set; }
    }
}
