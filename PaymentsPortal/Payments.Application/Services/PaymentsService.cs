using Payments.Domain.Models;
using Payments.Application.Contracts;
using Payments.Application.Dtos;

namespace Payments.Application.Services;

public class PaymentsService : IPaymentsService
{
    private readonly IPaymentsRepository _repository;
    private readonly IPaymentReferenceGenerator _referenceGenerator;
    private readonly IPaymentValidator _validator;

    public PaymentsService(
        IPaymentsRepository repository,
        IPaymentReferenceGenerator referenceGenerator,
        IPaymentValidator validator)
    {
        _repository = repository;
        _referenceGenerator = referenceGenerator;
        _validator = validator;
    }

    public async Task<PaymentResponse> CreateAsync(PaymentCreateRequest request)
    {
        _validator.ValidateCreate(request);

        // Prevent duplicates by ClientRequestId
        var existing = await _repository.GetByClientRequestIdAsync(request.ClientRequestId);
        if (existing != null)
        {
            return Map(existing);
        }

        var now = DateTime.UtcNow;
        var reference = await _referenceGenerator.GenerateReferenceAsync(now);

        var payment = new Payment
        {
            Amount = request.Amount,
            Currency = request.Currency.ToUpperInvariant(),
            ClientRequestId = request.ClientRequestId,
            CreatedAt = now,
            Reference = reference
        };

        await _repository.AddAsync(payment);
        await _repository.SaveChangesAsync();

        return Map(payment);
    }

    public async Task<IReadOnlyList<PaymentResponse>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return items
            .OrderByDescending(p => p.CreatedAt)
            .Select(Map)
            .ToList();
    }

    public async Task<PaymentResponse?> GetByIdAsync(int id)
    {
        var payment = await _repository.GetByIdAsync(id);
        return payment == null ? null : Map(payment);
    }

    public async Task<PaymentResponse?> UpdateAsync(int id, PaymentUpdateRequest request)
    {
        _validator.ValidateUpdate(request);

        var payment = await _repository.GetByIdAsync(id);
        if (payment == null) return null;

        payment.Amount = request.Amount;
        payment.Currency = request.Currency.ToUpperInvariant();

        await _repository.SaveChangesAsync();
        return Map(payment);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var payment = await _repository.GetByIdAsync(id);
        if (payment == null) return false;

        await _repository.DeleteAsync(payment);
        await _repository.SaveChangesAsync();
        return true;
    }

    private static PaymentResponse Map(Payment p) => new()
    {
        Id = p.Id,
        Reference = p.Reference,
        Amount = p.Amount,
        Currency = p.Currency,
        CreatedAt = p.CreatedAt,
        ClientRequestId = p.ClientRequestId
    };
}
