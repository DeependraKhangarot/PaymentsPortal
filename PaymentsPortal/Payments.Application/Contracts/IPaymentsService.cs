using Payments.Application.Dtos;

namespace Payments.Application.Contracts;

public interface IPaymentsService
{
    Task<PaymentResponse> CreateAsync(PaymentCreateRequest request);
    Task<IReadOnlyList<PaymentResponse>> GetAllAsync();
    Task<PaymentResponse?> GetByIdAsync(int id);
    Task<PaymentResponse?> UpdateAsync(int id, PaymentUpdateRequest request);
    Task<bool> DeleteAsync(int id);
}