using Payments.Domain.Models;

namespace Payments.Application.Contracts;

public interface IPaymentsRepository
{
    Task<Payment?> GetByIdAsync(int id);
    Task<Payment?> GetByClientRequestIdAsync(Guid clientRequestId);
    Task<IReadOnlyList<Payment>> GetAllAsync();
    Task AddAsync(Payment payment);
    Task DeleteAsync(Payment payment);
    Task SaveChangesAsync();
}
