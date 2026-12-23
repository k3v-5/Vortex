using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class OrderAdditionalChargeAuthorizationRecordConfiguration : IEntityTypeConfiguration<OrderAdditionalChargeAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<OrderAdditionalChargeAuthorizationRecord> entity)
    {
        entity.ToTable("OrderAdditionalChargeAuthorizationRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_OrderAdditionalChargeAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.OrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AdditionalChargeTypeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AdditionalChargeDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.RequestedAmount).HasPrecision(18, 4);
        entity.Property(e => e.AuthorizedAmount).HasPrecision(18, 4);
        entity.Property(e => e.CurrencyCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.AuthorizationStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.RequestedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.AuthorizationStatus, e.IsDeleted })
            .HasDatabaseName("IX_OrderAdditionalChargeAuthorizationRecords_Company_Status");
        entity.HasIndex(e => e.OrderId)
            .HasDatabaseName("IX_OrderAdditionalChargeAuthorizationRecords_OrderId");
    }
}

internal sealed class CommercialQuoteAuthorizationRecordConfiguration : IEntityTypeConfiguration<CommercialQuoteAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<CommercialQuoteAuthorizationRecord> entity)
    {
        entity.ToTable("CommercialQuoteAuthorizationRecords", "Commercial");
        entity.HasKey(e => e.Id).HasName("PK_CommercialQuoteAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.QuoteFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OriginLocation).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DestinationLocation).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TotalFreightRate).HasPrecision(18, 4);
        entity.Property(e => e.DiscountPercentage).HasPrecision(18, 4);
        entity.Property(e => e.NetFreightRate).HasPrecision(18, 4);
        entity.Property(e => e.CurrencyCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.AuthorizationStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.RequestedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Remarks).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.AuthorizationStatus, e.IsDeleted })
            .HasDatabaseName("IX_CommercialQuoteAuthorizationRecords_Company_Status");
        entity.HasIndex(e => e.CustomerId)
            .HasDatabaseName("IX_CommercialQuoteAuthorizationRecords_CustomerId");
    }
}

internal sealed class TripComplementaryExpenseAuthorizationRecordConfiguration : IEntityTypeConfiguration<TripComplementaryExpenseAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<TripComplementaryExpenseAuthorizationRecord> entity)
    {
        entity.ToTable("TripComplementaryExpenseAuthorizationRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_TripComplementaryExpenseAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ExpenseTypeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ExpenseConcept).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TripFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DispatchOrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.Property(e => e.CurrencyCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.AuthorizationStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.RequestedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Remarks).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.AuthorizationStatus, e.IsDeleted })
            .HasDatabaseName("IX_TripComplementaryExpenseAuthorizationRecords_Company_Status");
        entity.HasIndex(e => e.OperatorEmployeeId)
            .HasDatabaseName("IX_TripComplementaryExpenseAuthorizationRecords_OperatorEmployeeId");
    }
}

internal sealed class EcmDownloadExpenseAuthorizationRecordConfiguration : IEntityTypeConfiguration<EcmDownloadExpenseAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<EcmDownloadExpenseAuthorizationRecord> entity)
    {
        entity.ToTable("EcmDownloadExpenseAuthorizationRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_EcmDownloadExpenseAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.UnitNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OriginalExpenseAmount).HasPrecision(18, 4);
        entity.Property(e => e.DeductibleExpenseAmount).HasPrecision(18, 4);
        entity.Property(e => e.CurrencyCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.AuthorizationStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.RequestedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.AuthorizationStatus, e.IsDeleted })
            .HasDatabaseName("IX_EcmDownloadExpenseAuthorizationRecords_Company_Status");
        entity.HasIndex(e => e.OperatorEmployeeId)
            .HasDatabaseName("IX_EcmDownloadExpenseAuthorizationRecords_OperatorEmployeeId");
    }
}

internal sealed class PerDiemViaticosAuthorizationRecordConfiguration : IEntityTypeConfiguration<PerDiemViaticosAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<PerDiemViaticosAuthorizationRecord> entity)
    {
        entity.ToTable("PerDiemViaticosAuthorizationRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_PerDiemViaticosAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.EmployeeName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TravelPurpose).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TransportMode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RequestedAmount).HasPrecision(18, 4);
        entity.Property(e => e.AuthorizedAmount).HasPrecision(18, 4);
        entity.Property(e => e.CurrencyCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.AuthorizationStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.RequestedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.AuthorizationStatus, e.IsDeleted })
            .HasDatabaseName("IX_PerDiemViaticosAuthorizationRecords_Company_Status");
        entity.HasIndex(e => e.EmployeeId)
            .HasDatabaseName("IX_PerDiemViaticosAuthorizationRecords_EmployeeId");
    }
}

internal sealed class ProcurementPurchaseOrderAuthorizationRecordConfiguration : IEntityTypeConfiguration<ProcurementPurchaseOrderAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<ProcurementPurchaseOrderAuthorizationRecord> entity)
    {
        entity.ToTable("ProcurementPurchaseOrderAuthorizationRecords", "Procurement");
        entity.HasKey(e => e.Id).HasName("PK_ProcurementPurchaseOrderAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.PurchaseOrderFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VendorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.DestinationWarehouse).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PaymentTerms).HasMaxLength(50).IsRequired();
        entity.Property(e => e.InvoiceSeries).HasMaxLength(20).IsRequired();
        entity.Property(e => e.InvoiceNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.CurrencyCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.AuthorizationStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.RequestedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Remarks).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);

        entity.HasIndex(e => new { e.CompanyId, e.AuthorizationStatus, e.IsDeleted })
            .HasDatabaseName("IX_ProcurementPurchaseOrderAuthorizationRecords_Company_Status");
        entity.HasIndex(e => e.VendorId)
            .HasDatabaseName("IX_ProcurementPurchaseOrderAuthorizationRecords_VendorId");
    }
}
