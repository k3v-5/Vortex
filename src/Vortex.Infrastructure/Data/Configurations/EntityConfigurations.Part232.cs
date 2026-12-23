using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class RequisitionLineReportLegacyRecordConfiguration : IEntityTypeConfiguration<RequisitionLineReportLegacyRecord>
{
    public void Configure(EntityTypeBuilder<RequisitionLineReportLegacyRecord> entity)
    {
        entity.ToTable("RequisitionLineReportLegacyRecords", "Governance");
        entity.HasKey(e => e.Id).HasName("PK_RequisitionLineReportLegacyRecords");
        entity.Property(e => e.RequesterName).HasMaxLength(140).IsRequired();
        entity.Property(e => e.DestinationName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.ProductCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ProductName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.StatusDescription).HasMaxLength(40).IsRequired();
        entity.Property(e => e.WarehouseName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.UnitOfMeasure).HasMaxLength(30).IsRequired();
        entity.Property(e => e.UnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.RequestedQuantity).HasPrecision(18, 4);
        entity.Property(e => e.SuppliedQuantity).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.RequisitionNumber, e.RequisitionDateUtc }).HasDatabaseName("IX_RequisitionLineReport_Company_Req_Date");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PendingBillingOrderLegacyRecordConfiguration : IEntityTypeConfiguration<PendingBillingOrderLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PendingBillingOrderLegacyRecord> entity)
    {
        entity.ToTable("PendingBillingOrderLegacyRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_PendingBillingOrderLegacyRecords");
        entity.Property(e => e.ClientName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.CustomerInternalFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.CartaPorteFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.EconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OperatorName).HasMaxLength(140).IsRequired();
        entity.Property(e => e.ContainerRef).HasMaxLength(60).IsRequired();
        entity.Property(e => e.CurrencyCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.BillingStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.InvoiceSeries).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SubtotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.IvaAmount).HasPrecision(18, 4);
        entity.Property(e => e.RetAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.ClientId, e.BillingStatus }).HasDatabaseName("IX_PendingBillingOrder_Company_Client_Status");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PendingBillingOrderOtherChargeRecordConfiguration : IEntityTypeConfiguration<PendingBillingOrderOtherChargeRecord>
{
    public void Configure(EntityTypeBuilder<PendingBillingOrderOtherChargeRecord> entity)
    {
        entity.ToTable("PendingBillingOrderOtherChargeRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_PendingBillingOrderOtherChargeRecords");
        entity.Property(e => e.ConceptCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(160).IsRequired();
        entity.Property(e => e.CurrencyCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Amount).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.OrderRecordId, e.IsInvoiced }).HasDatabaseName("IX_PendingBillingOtherCharge_Company_Order");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PendingDispatchOrderLegacyRecordConfiguration : IEntityTypeConfiguration<PendingDispatchOrderLegacyRecord>
{
    public void Configure(EntityTypeBuilder<PendingDispatchOrderLegacyRecord> entity)
    {
        entity.ToTable("PendingDispatchOrderLegacyRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_PendingDispatchOrderLegacyRecords");
        entity.Property(e => e.OrderFolio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ClientName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.OriginName).HasMaxLength(140).IsRequired();
        entity.Property(e => e.DestinationName).HasMaxLength(140).IsRequired();
        entity.Property(e => e.TripType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.UnitStateFlag).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DriverStateFlag).HasMaxLength(30).IsRequired();
        entity.Property(e => e.PreviousTripLastDestination).HasMaxLength(140).IsRequired();
        entity.Property(e => e.DispatchStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SpecialInstructions).HasMaxLength(300).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.OrderFolio, e.DispatchStatus }).HasDatabaseName("IX_PendingDispatchOrder_Company_Folio_Status");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
