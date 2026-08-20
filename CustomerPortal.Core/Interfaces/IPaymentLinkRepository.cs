using CustomerPortal.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerPortal.Core.Interfaces
{
    public interface IPaymentLinkRepository
    {
        Task<PaymentLink> AddAsync(PaymentLink link);
        Task<PaymentLink?> GetByStripeLinkIdAsync(string stripePaymentLinkId);
        Task UpdateAsync(PaymentLink link);
    }
}
