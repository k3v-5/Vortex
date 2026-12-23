using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class VendorComplianceDocumentRecordConfiguration : IEntityTypeConfiguration<VendorComplianceDocumentRecord>
{
    public void Configure(EntityTypeBuilder<VendorComplianceDocumentRecord> entity)
    {
        entity.ToTable("VendorComplianceDocumentRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_VendorComplianceDocumentRecords");
        entity.Property(e => e.VendorName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.VendorRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DocumentType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DocumentFolio).HasMaxLength(80).IsRequired();
        entity.Property(e => e.FileName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Sha256Hash).HasMaxLength(80);
        entity.Property(e => e.VerificationStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.VerifiedBy).HasMaxLength(100);
        entity.Property(e => e.ComplianceNotes).HasMaxLength(400);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.VendorId, e.DocumentType }).HasDatabaseName("IX_VendorComplianceDocumentRecords_CompanyVendorDoc");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PendingVinBillingQueueRecordConfiguration : IEntityTypeConfiguration<PendingVinBillingQueueRecord>
{
    public void Configure(EntityTypeBuilder<PendingVinBillingQueueRecord> entity)
    {
        entity.ToTable("PendingVinBillingQueueRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_PendingVinBillingQueueRecords");
        entity.Property(e => e.ClienteFactura).HasMaxLength(180).IsRequired();
        entity.Property(e => e.CorridorType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.DistributorName).HasMaxLength(140);
        entity.Property(e => e.FolioBitacora).HasMaxLength(50).IsRequired();
        entity.Property(e => e.LocalidadOrigen).HasMaxLength(120).IsRequired();
        entity.Property(e => e.LocalidadDestino).HasMaxLength(120).IsRequired();
        entity.Property(e => e.UltimoDestino).HasMaxLength(120);
        entity.Property(e => e.Referencia).HasMaxLength(80);
        entity.Property(e => e.Vin).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Importe).HasPrecision(18, 4);
        entity.Property(e => e.Moneda).HasMaxLength(10).IsRequired();
        entity.Property(e => e.KmCliente).HasPrecision(18, 4);
        entity.Property(e => e.TarifaRutaMostrar).HasMaxLength(80);
        entity.Property(e => e.CartaPorteFolio).HasMaxLength(80);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ClienteId, e.Vin }).HasDatabaseName("IX_PendingVinBillingQueueRecords_CompanyClientVin");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class PendingStampPreInvoiceRecordConfiguration : IEntityTypeConfiguration<PendingStampPreInvoiceRecord>
{
    public void Configure(EntityTypeBuilder<PendingStampPreInvoiceRecord> entity)
    {
        entity.ToTable("PendingStampPreInvoiceRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_PendingStampPreInvoiceRecords");
        entity.Property(e => e.ClientChannel).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Serie).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.CustomerRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.OriginCity).HasMaxLength(120);
        entity.Property(e => e.DestinationCity).HasMaxLength(120);
        entity.Property(e => e.OriginDistributor).HasMaxLength(120);
        entity.Property(e => e.DestinationDistributor).HasMaxLength(120);
        entity.Property(e => e.BaseAmount).HasPrecision(18, 4);
        entity.Property(e => e.FuelAdjustmentAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.AddendaType).HasMaxLength(60);
        entity.Property(e => e.SupportDocumentFolio).HasMaxLength(120);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ClientChannel, e.Serie, e.Folio }).HasDatabaseName("IX_PendingStampPreInvoiceRecords_CompanyChannelFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SettlementCfdiStampReportRecordConfiguration : IEntityTypeConfiguration<SettlementCfdiStampReportRecord>
{
    public void Configure(EntityTypeBuilder<SettlementCfdiStampReportRecord> entity)
    {
        entity.ToTable("SettlementCfdiStampReportRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_SettlementCfdiStampReportRecords");
        entity.Property(e => e.SettlementFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Serie).HasMaxLength(20).IsRequired();
        entity.Property(e => e.PayrollPeriodCode).HasMaxLength(40);
        entity.Property(e => e.EmployeeCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(180).IsRequired();
        entity.Property(e => e.EmployeeRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.BankReference).HasMaxLength(80);
        entity.Property(e => e.GrossAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalDeductions).HasPrecision(18, 4);
        entity.Property(e => e.NetSettlementAmount).HasPrecision(18, 4);
        entity.Property(e => e.StampStatus).HasMaxLength(30).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(60);
        entity.Property(e => e.PacName).HasMaxLength(80);
        entity.Property(e => e.PdfDocumentName).HasMaxLength(160);
        entity.Property(e => e.LastStampError).HasMaxLength(400);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.StampStatus, e.SettlementFolio }).HasDatabaseName("IX_SettlementCfdiStampReportRecords_CompanyStatusFolio");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class WeeklyCashFlowForecastRecordConfiguration : IEntityTypeConfiguration<WeeklyCashFlowForecastRecord>
{
    public void Configure(EntityTypeBuilder<WeeklyCashFlowForecastRecord> entity)
    {
        entity.ToTable("WeeklyCashFlowForecastRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_WeeklyCashFlowForecastRecords");
        entity.Property(e => e.FlowType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ProjectedAmount).HasPrecision(18, 4);
        entity.Property(e => e.RealizedAmount).HasPrecision(18, 4);
        entity.Property(e => e.Variance).HasPrecision(18, 4);
        entity.Property(e => e.CertaintyLevel).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(300).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.WeekYear, e.WeekNumber, e.FlowType }).HasDatabaseName("IX_WeeklyCashFlowForecastRecords_CompanyWeekFlow");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
