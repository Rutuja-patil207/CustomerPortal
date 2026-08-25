using CustomerPortal.Core.Entities;
using CustomerPortal.Core.Interfaces;
using CustomerPortal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerPortal.Infrastructure.Repositories
{
    public  class PaymentLinkRepository :IPaymentLinkRepository
    {
        private readonly AppDbContext _db;

        public PaymentLinkRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<PaymentLink> AddAsync(PaymentLink link)
        {
             _db.PaymentLinks.Add(link);
            await _db.SaveChangesAsync();
            return link;
        }
        public async Task<PaymentLink?> GetByStripeLinkIdAsync(string stripePaymentLinkId)
        {
           return await _db.PaymentLinks.FirstOrDefaultAsync(p=>p.StripePaymentLinkId == stripePaymentLinkId);
        }

        public async Task UpdateAsync(PaymentLink link)
        {
            _db.PaymentLinks.Update(link);
            await _db.SaveChangesAsync();
        }
    }
}
