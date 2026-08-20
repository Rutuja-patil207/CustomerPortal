using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerPortal.Core.DTO
{
    public  class CreateCustomerRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; }=string.Empty;
        public string? Phone {  get; set; }
    }
}
