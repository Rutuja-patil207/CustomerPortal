using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerPortal.Core.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; }=string.Empty;
        public string? Phone { get; set; }

        //stripe customer ID
        public string ? StripeCustomerId { get; set; }
        public DateTime CreatedAt {  get; set; }=DateTime.UtcNow;

        //for One to many collection we add both properties  
        public ICollection<PaymentLink> PaymentLinks { get; set; } = new List<PaymentLink>();
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
