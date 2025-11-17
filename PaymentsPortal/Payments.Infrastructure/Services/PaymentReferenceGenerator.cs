using Microsoft.EntityFrameworkCore;
using Payments.Application.Contracts;
using Payments.Infrastructure.Persistence;

namespace Payments.Infrastructure.Services;

public class PaymentReferenceGenerator : IPaymentReferenceGenerator
{
    private readonly PaymentsDbContext _db;

    public PaymentReferenceGenerator(PaymentsDbContext db)
    {
        _db = db;
    }

    public async Task<string> GenerateReferenceAsync(DateTime date)
    {
        var datePart = date.ToString("yyyyMMdd");
        var prefix = $"PAY-{datePart}-";

        var sameDayRefs = await _db.Payments
            .Where(p => p.Reference.StartsWith(prefix))
            .Select(p => p.Reference)
            .ToListAsync();

        var nextSeq = 1;
        if (sameDayRefs.Any())
        {
            var maxSeq = sameDayRefs
                .Select(r => int.Parse(r.Split('-')[2]))
                .Max();
            nextSeq = maxSeq + 1;
        }

        return $"{prefix}{nextSeq:0000}";
    }
}