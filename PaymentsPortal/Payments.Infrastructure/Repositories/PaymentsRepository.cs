using Payments.Domain.Models;
using Payments.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Payments.Application.Contracts;

namespace Payments.Infrastructure.Repositories
{
    public class PaymentsRepository : IPaymentsRepository
    {
        private readonly PaymentsDbContext _db;

        public PaymentsRepository(PaymentsDbContext db)
        {
            _db = db;
        }

        public Task<Payment?> GetByIdAsync(int id) =>
            _db.Payments.FirstOrDefaultAsync(p => p.Id == id);

        public Task<Payment?> GetByClientRequestIdAsync(Guid clientRequestId) =>
            _db.Payments.FirstOrDefaultAsync(p => p.ClientRequestId == clientRequestId);

        public async Task<IReadOnlyList<Payment>> GetAllAsync() =>
            await _db.Payments.AsNoTracking().ToListAsync();

        public async Task AddAsync(Payment payment)
        {
            await _db.Payments.AddAsync(payment);
        }

        public Task DeleteAsync(Payment payment)
        {
            _db.Payments.Remove(payment);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync() => _db.SaveChangesAsync();
    }
}
