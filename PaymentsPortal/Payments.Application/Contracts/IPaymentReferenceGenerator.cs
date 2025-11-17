using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payments.Application.Contracts
{
    public interface IPaymentReferenceGenerator
    {
        Task<string> GenerateReferenceAsync(DateTime date);
    }
}
