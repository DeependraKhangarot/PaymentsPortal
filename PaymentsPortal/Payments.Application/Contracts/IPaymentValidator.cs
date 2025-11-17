using Payments.Application.Dtos;

namespace Payments.Application.Contracts;

public interface IPaymentValidator
{
    void ValidateCreate(PaymentCreateRequest request);
    void ValidateUpdate(PaymentUpdateRequest request);
}