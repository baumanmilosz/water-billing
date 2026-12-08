using Microsoft.EntityFrameworkCore;
using WaterBilling.Web.Models;

namespace WaterBilling.Web.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Meter> Meters => Set<Meter>();
    public DbSet<MeterReading> MeterReadings => Set<MeterReading>();
    public DbSet<Tariff> Tariffs => Set<Tariff>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceLine> InvoiceLines => Set<InvoiceLine>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(c => c.Name).HasMaxLength(200).IsRequired();
            entity.Property(c => c.TaxId).HasMaxLength(20).IsRequired();
            entity.Property(c => c.Address).HasMaxLength(300).IsRequired();
        });

        modelBuilder.Entity<Meter>(entity =>
        {
            entity.Property(m => m.SerialNumber).HasMaxLength(50).IsRequired();
            entity.Property(m => m.ServiceAddress).HasMaxLength(300).IsRequired();
            entity.HasIndex(m => m.SerialNumber).IsUnique();

            entity.HasOne(m => m.Customer)
                .WithMany(c => c.Meters)
                .HasForeignKey(m => m.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MeterReading>(entity =>
        {
            entity.Property(r => r.ReadingM3).HasPrecision(18, 3);

            entity.HasOne(r => r.Meter)
                .WithMany(m => m.Readings)
                .HasForeignKey(r => r.MeterId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Tariff>(entity =>
        {
            entity.Property(t => t.WaterPricePerM3).HasPrecision(18, 2);
            entity.Property(t => t.SewagePricePerM3).HasPrecision(18, 2);
            entity.Property(t => t.MonthlyFee).HasPrecision(18, 2);
            entity.Property(t => t.VatRate).HasPrecision(5, 4);
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.Property(i => i.Number).HasMaxLength(30).IsRequired();
            entity.Property(i => i.Net).HasPrecision(18, 2);
            entity.Property(i => i.Vat).HasPrecision(18, 2);
            entity.Property(i => i.Gross).HasPrecision(18, 2);
            entity.HasIndex(i => i.Number).IsUnique();

            entity.HasOne(i => i.Customer)
                .WithMany()
                .HasForeignKey(i => i.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(i => i.Meter)
                .WithMany(m => m.Invoices)
                .HasForeignKey(i => i.MeterId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<InvoiceLine>(entity =>
        {
            entity.Property(l => l.Description).HasMaxLength(200).IsRequired();
            entity.Property(l => l.Unit).HasMaxLength(10).IsRequired();
            entity.Property(l => l.Quantity).HasPrecision(18, 3);
            entity.Property(l => l.UnitNetPrice).HasPrecision(18, 2);
            entity.Property(l => l.VatRate).HasPrecision(5, 4);
            entity.Property(l => l.Net).HasPrecision(18, 2);
            entity.Property(l => l.Vat).HasPrecision(18, 2);
            entity.Property(l => l.Gross).HasPrecision(18, 2);

            entity.HasOne(l => l.Invoice)
                .WithMany(i => i.Lines)
                .HasForeignKey(l => l.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
