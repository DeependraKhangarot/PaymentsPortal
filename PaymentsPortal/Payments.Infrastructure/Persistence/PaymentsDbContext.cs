using Microsoft.EntityFrameworkCore;
using Payments.Domain.Models;

namespace Payments.Infrastructure.Persistence;

public class PaymentsDbContext : DbContext
{
    public PaymentsDbContext(DbContextOptions<PaymentsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var entity = modelBuilder.Entity<Payment>();

        entity.HasKey(p => p.Id);

        entity.Property(p => p.Reference)
            .IsRequired()
            .HasMaxLength(32);

        entity.HasIndex(p => p.Reference).IsUnique();
        entity.HasIndex(p => p.ClientRequestId).IsUnique();

        entity.Property(p => p.Amount)
            .HasColumnType("decimal(18,2)");

        entity.Property(p => p.Currency)
            .IsRequired()
            .HasMaxLength(3);
    }
}
