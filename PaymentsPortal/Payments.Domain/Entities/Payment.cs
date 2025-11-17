using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payments.Domain.Entities
{
    public class Payment
    {
        public int Id { get; set; }
        public string Reference { get; set; } = null!;   

        public decimal Amount { get; set; }
        public string Currency { get; set; } = null!;   

        public DateTime CreatedAt { get; set; }            
        public Guid ClientRequestId { get; set; }          
    }
}
