using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerPortal.Core.DTO
{
    public class TransactionfilterRequest
    {
        public int CustomerId {  get; set; }    
        public DateTime? Fromdate {  get; set; }
        public DateTime? ToDate { get; set; }
    }
}
