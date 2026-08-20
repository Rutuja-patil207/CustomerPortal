using CustomerPortal.Core.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerPortal.Core.Services
{
    public interface IPaymentService
    {
        Task<PaymentLinkResult> CreatePaymentLinkAsync(CreatePaymentLinkRequest request);
    }
}
