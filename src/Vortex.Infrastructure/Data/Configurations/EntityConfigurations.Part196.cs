using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class LeaseInvoiceUnitReconciliationRecordConfiguration : IEntityTypeConfiguration<LeaseInvoiceUnitReconciliationRecord>
{
    public void Configure(EntityTypeBuilder<LeaseInvoiceUnitReconciliationRecord> entity)
    {
        entity.ToTable("LeaseInvoiceUnitReconciliationRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_LeaseInvoiceUnitReconciliationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(80).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.UnitSubtype).HasMaxLength(60).IsRequired();
        entity.Property(e => e.LeaseAmount).HasPrecision(18, 4);
        entity.Property(e => e.InvoiceTotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.VendorInvoiceId, e.UnitId, e.Status }).HasDatabaseName("IX_LeaseInvUnitRec_Comp_Inv_Unit");
    }
}

internal sealed class FuelLoadTripBitacoraLinkRecordConfiguration : IEntityTypeConfiguration<FuelLoadTripBitacoraLinkRecord>
{
    public void Configure(EntityTypeBuilder<FuelLoadTripBitacoraLinkRecord> entity)
    {
        entity.ToTable("FuelLoadTripBitacoraLinkRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_FuelLoadTripBitacoraLinkRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.FuelLoadingFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TripBitacoraFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.LitersLoaded).HasPrecision(18, 4);
        entity.Property(e => e.KilometersDelta).HasPrecision(18, 4);
        entity.Property(e => e.CalculatedYieldKmL).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FuelLoadingEventId, e.TripAssignmentId }).HasDatabaseName("IX_FuelBitacoraLink_Comp_Load_Trip");
    }
}

internal sealed class FuelLoadCxPLinkLegacyRecordConfiguration : IEntityTypeConfiguration<FuelLoadCxPLinkLegacyRecord>
{
    public void Configure(EntityTypeBuilder<FuelLoadCxPLinkLegacyRecord> entity)
    {
        entity.ToTable("FuelLoadCxPLinkLegacyRecords", "FuelManagement");
        entity.HasKey(e => e.Id).HasName("PK_FuelLoadCxPLinkLegacyRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.CxPFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.VendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Liters).HasPrecision(18, 4);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.LineAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.CxPInvoiceId, e.FuelLoadingEventId }).HasDatabaseName("IX_FuelLoadCxP_Comp_Cxp_Load");
    }
}

internal sealed class FuelInvoiceChargeReconciliationRecordConfiguration : IEntityTypeConfiguration<FuelInvoiceChargeReconciliationRecord>
{
    public void Configure(EntityTypeBuilder<FuelInvoiceChargeReconciliationRecord> entity)
    {
        entity.ToTable("FuelInvoiceChargeReconciliationRecords", "FuelManagement");
        entity.HasKey(e => e.Id).HasName("PK_FuelInvoiceChargeReconciliationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(80).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Liters).HasPrecision(18, 4);
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.LineAmount).HasPrecision(18, 4);
        entity.Property(e => e.InvoiceDiscount).HasPrecision(18, 4);
        entity.Property(e => e.InvoiceCommission).HasPrecision(18, 4);
        entity.Property(e => e.InvoiceCommissionVat).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.VendorInvoiceId, e.FuelLoadingEventId }).HasDatabaseName("IX_FuelInvChargeRec_Comp_Inv_Load");
    }
}

internal sealed class TollTicketInvoiceReconciliationRecordConfiguration : IEntityTypeConfiguration<TollTicketInvoiceReconciliationRecord>
{
    public void Configure(EntityTypeBuilder<TollTicketInvoiceReconciliationRecord> entity)
    {
        entity.ToTable("TollTicketInvoiceReconciliationRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_TollTicketInvoiceReconciliationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.TagNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TollBoothName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TollAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.VendorInvoiceId, e.IaveTagTransactionId }).HasDatabaseName("IX_TollTickInvRec_Comp_Inv_Tx");
    }
}

internal sealed class IaveInvoiceExcelReconciliationRecordConfiguration : IEntityTypeConfiguration<IaveInvoiceExcelReconciliationRecord>
{
    public void Configure(EntityTypeBuilder<IaveInvoiceExcelReconciliationRecord> entity)
    {
        entity.ToTable("IaveInvoiceExcelReconciliationRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_IaveInvoiceExcelReconciliationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.TagNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.VehicleUnitNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TollBoothName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.CrossingAmount).HasPrecision(18, 4);
        entity.Property(e => e.SourceMode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.VendorInvoiceId, e.IaveTagTransactionId }).HasDatabaseName("IX_IaveInvExcelRec_Comp_Inv_Tx");
    }
}
