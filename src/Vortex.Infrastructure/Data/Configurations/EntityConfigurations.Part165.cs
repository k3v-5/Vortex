using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class VacationNonTakenPayrollSettlementRecordConfiguration : IEntityTypeConfiguration<VacationNonTakenPayrollSettlementRecord>
{
    public void Configure(EntityTypeBuilder<VacationNonTakenPayrollSettlementRecord> entity)
    {
        entity.ToTable("VacationNonTakenPayrollSettlements", "EmployeeVacations");
        entity.HasKey(e => e.Id).HasName("PK_VacationNonTakenPayrollSettlements");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.Employee).WithMany().HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.VacationPeriod).WithMany().HasForeignKey(e => e.VacationPeriodId).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne(e => e.PayrollCompanyPeriod).WithMany().HasForeignKey(e => e.PayrollCompanyPeriodId).OnDelete(DeleteBehavior.SetNull);
        entity.Property(e => e.SettlementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DailySalarySnapshot).HasPrecision(18, 2);
        entity.Property(e => e.BasePayAmount).HasPrecision(18, 2);
        entity.Property(e => e.VacationBonusAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalPaidAmount).HasPrecision(18, 2);
        entity.Property(e => e.PayPeriodicity).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(300);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.PaymentDateUtc })
            .HasDatabaseName("IX_VacationNonTakenPayrollSettlements_Company_Emp_PayDate");
    }
}

internal sealed class YardContainerManeuverVoucherConfiguration : IEntityTypeConfiguration<YardContainerManeuverVoucher>
{
    public void Configure(EntityTypeBuilder<YardContainerManeuverVoucher> entity)
    {
        entity.ToTable("YardContainerManeuverVouchers", "Operations");
        entity.HasKey(e => e.Id).HasName("PK_YardContainerManeuverVouchers");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.OperatingBase).WithMany().HasForeignKey(e => e.OperatingBaseId).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne(e => e.CustomerShippingOrder).WithMany().HasForeignKey(e => e.CustomerShippingOrderId).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne(e => e.Employee).WithMany().HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.SetNull);
        entity.Property(e => e.BookingReference).HasMaxLength(80).IsRequired();
        entity.Property(e => e.ContainerNumber).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Seals).HasMaxLength(120);
        entity.Property(e => e.VendorName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.ExternalOperatorName).HasMaxLength(160);
        entity.Property(e => e.Observations).HasMaxLength(400);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.BookingReference, e.ContainerNumber })
            .HasDatabaseName("IX_YardContainerManeuverVouchers_Company_Booking_Container");
    }
}

internal sealed class YardContainerManeuverInvoiceLinkConfiguration : IEntityTypeConfiguration<YardContainerManeuverInvoiceLink>
{
    public void Configure(EntityTypeBuilder<YardContainerManeuverInvoiceLink> entity)
    {
        entity.ToTable("YardContainerManeuverInvoiceLinks", "Operations");
        entity.HasKey(e => e.Id).HasName("PK_YardContainerManeuverInvoiceLinks");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.Voucher).WithMany().HasForeignKey(e => e.YardContainerManeuverVoucherId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.MatchedAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.YardContainerManeuverVoucherId })
            .HasDatabaseName("IX_YardContainerManeuverInvoiceLinks_Company_Voucher");
    }
}
