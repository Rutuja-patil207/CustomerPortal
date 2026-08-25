using CustomerPortal.Core.DTO;
using CustomerPortal.Core.Entities;
using CustomerPortal.Core.Interfaces;
using CustomerPortal.Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerPortal.Infrastructure.AppServices
{
    public  class CustomerService :ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IStripeService _stripeService;

        public CustomerService(ICustomerRepository customerRepo , IStripeService stripeService)
        {
            _customerRepository = customerRepo;
            _stripeService = stripeService;
        }

        public Task<List<Customer>> GetAllCustomersAsync()
        {
            return _customerRepository.GetAllAsync();
        }

        public async Task<Customer> CreateCustomerAsync(CreateCustomerRequest request)
        {
            //Build the Entity from the incoming DTO 
            var customer = new Customer
            {
                Name = request.Name,
                Email = request.Email,
                Phone = request.Phone
            };

            //Register the customer stripe first , get back the stripe Id
            customer.StripeCustomerId=await _stripeService.CreateOrGetStripeCustomerAsync(customer);

            //save the Customers in DB.
            return await _customerRepository.AddAsync(customer);
        }
    }
}
