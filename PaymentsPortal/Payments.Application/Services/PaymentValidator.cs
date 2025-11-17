using Payments.Application.Contracts;
using Payments.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payments.Application.Services
{
    public class PaymentValidator : IPaymentValidator
    {
        private static readonly HashSet<string> AllowedCurrencies =
            new(StringComparer.OrdinalIgnoreCase) { "USD", "EUR", "INR", "GBP" };

        public void ValidateCreate(PaymentCreateRequest request)
        {
            if (request.Amount <= 0)
                throw new ArgumentException("Amount must be greater than 0.");

            if (!AllowedCurrencies.Contains(request.Currency))
                throw new ArgumentException("Currency must be one of USD, EUR, INR, GBP.");

            if (request.ClientRequestId == Guid.Empty)
                throw new ArgumentException("ClientRequestId is required.");
        }

        public void ValidateUpdate(PaymentUpdateRequest request)
        {
            if (request.Amount <= 0)
                throw new ArgumentException("Amount must be greater than 0.");

            if (!AllowedCurrencies.Contains(request.Currency))
                throw new ArgumentException("Currency must be one of USD, EUR, INR, GBP.");
        }
    }
}
