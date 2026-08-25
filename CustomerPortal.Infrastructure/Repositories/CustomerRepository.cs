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
    public  class CustomerRepository:ICustomerRepository
    {
        private readonly AppDbContext _db;

        public CustomerRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Customer>> GetAllAsync()
        {
          return   await _db.Customers.OrderBy(c => c.Name).ToListAsync();
        }
        public async Task<Customer?> GetByIdAsync(int id)
        {
           return await _db.Customers.FindAsync(id);
        }

        public async Task<Customer> AddAsync(Customer customer)
        {
          _db.Customers.Add(customer);
            await _db.SaveChangesAsync();
            return customer;
        }
    }
}
