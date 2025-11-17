using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payments.Application.Dtos
{
    public class PaymentCreateRequest
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; } = null!;
        public Guid ClientRequestId { get; set; }
    }
}
