using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class StatutoryHolidayCalendarRecordConfiguration : IEntityTypeConfiguration<StatutoryHolidayCalendarRecord>
{
    public void Configure(EntityTypeBuilder<StatutoryHolidayCalendarRecord> entity)
    {
        entity.ToTable("StatutoryHolidayCalendarRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_StatutoryHolidayCalendarRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.HolidayName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.OvertimePremiumMultiplier).HasPrecision(18, 4);
        entity.Property(e => e.OperationalImpactLevel).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.FiscalMonth }).HasDatabaseName("IX_StatutoryHolidayCalendarRecords_Company_Year_Month");
        entity.HasIndex(e => new { e.CompanyId, e.HolidayDate }).HasDatabaseName("IX_StatutoryHolidayCalendarRecords_Company_Date");
    }
}

internal sealed class OperatorTaxRateAdjustmentAuthorizationRecordConfiguration : IEntityTypeConfiguration<OperatorTaxRateAdjustmentAuthorizationRecord>
{
    public void Configure(EntityTypeBuilder<OperatorTaxRateAdjustmentAuthorizationRecord> entity)
    {
        entity.ToTable("OperatorTaxRateAdjustmentAuthorizationRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_OperatorTaxRateAdjustmentAuthorizationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.OperatorCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OperatorFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.InfonavitCreditNumber).HasMaxLength(50);
        entity.Property(e => e.InfonavitRetentionRateOrAmount).HasPrecision(18, 4);
        entity.Property(e => e.TaxRegimeCode).HasMaxLength(50);
        entity.Property(e => e.CurrentIsrRetentionRate).HasPrecision(18, 4);
        entity.Property(e => e.RequestedIsrRetentionRate).HasPrecision(18, 4);
        entity.Property(e => e.AdjustmentReason).HasMaxLength(300);
        entity.Property(e => e.AuthorizationStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.AuthorizationNotes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.OperatorId }).HasDatabaseName("IX_OperatorTaxRateAdjustmentAuth_Company_Operator");
        entity.HasIndex(e => new { e.CompanyId, e.AuthorizationStatus }).HasDatabaseName("IX_OperatorTaxRateAdjustmentAuth_Company_Status");
    }
}

internal sealed class SatCfdiCancellationSyncRecordConfiguration : IEntityTypeConfiguration<SatCfdiCancellationSyncRecord>
{
    public void Configure(EntityTypeBuilder<SatCfdiCancellationSyncRecord> entity)
    {
        entity.ToTable("SatCfdiCancellationSyncRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_SatCfdiCancellationSyncRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ReceptorRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200);
        entity.Property(e => e.InvoiceTotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.CancellationMotiveCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ReplacementUuid).HasMaxLength(100);
        entity.Property(e => e.SatCancellationStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SatAcceptanceStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.SatSyncNotes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceId }).HasDatabaseName("IX_SatCfdiCancellationSyncRecords_Company_Invoice");
        entity.HasIndex(e => new { e.CompanyId, e.FiscalUuid }).HasDatabaseName("IX_SatCfdiCancellationSyncRecords_Company_Uuid");
    }
}

internal sealed class VendorAdvanceCancellationRecordConfiguration : IEntityTypeConfiguration<VendorAdvanceCancellationRecord>
{
    public void Configure(EntityTypeBuilder<VendorAdvanceCancellationRecord> entity)
    {
        entity.ToTable("VendorAdvanceCancellationRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_VendorAdvanceCancellationRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AdvanceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ExpenseConcept).HasMaxLength(150);
        entity.Property(e => e.AccountingAccountNumber).HasMaxLength(50);
        entity.Property(e => e.AdvanceOriginalAmount).HasPrecision(18, 4);
        entity.Property(e => e.AdvanceCancelledAmount).HasPrecision(18, 4);
        entity.Property(e => e.CancellationStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CancellationReason).HasMaxLength(300);
        entity.Property(e => e.CancelledBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.AdvanceId }).HasDatabaseName("IX_VendorAdvanceCancellationRecords_Company_Advance");
        entity.HasIndex(e => new { e.CompanyId, e.VendorId }).HasDatabaseName("IX_VendorAdvanceCancellationRecords_Company_Vendor");
    }
}

internal sealed class VendorAdvanceBalanceAdjustmentRecordConfiguration : IEntityTypeConfiguration<VendorAdvanceBalanceAdjustmentRecord>
{
    public void Configure(EntityTypeBuilder<VendorAdvanceBalanceAdjustmentRecord> entity)
    {
        entity.ToTable("VendorAdvanceBalanceAdjustmentRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_VendorAdvanceBalanceAdjustmentRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AdvanceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.VendorName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.OriginalBalanceAmount).HasPrecision(18, 4);
        entity.Property(e => e.AdjustedBalanceAmount).HasPrecision(18, 4);
        entity.Property(e => e.ReleasedAmount).HasPrecision(18, 4);
        entity.Property(e => e.AdjustmentType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AdjustmentStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.JustificationNotes).HasMaxLength(500);
        entity.Property(e => e.AdjustedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.AdvanceId }).HasDatabaseName("IX_VendorAdvanceBalanceAdjustmentRecords_Company_Advance");
        entity.HasIndex(e => new { e.CompanyId, e.VendorId }).HasDatabaseName("IX_VendorAdvanceBalanceAdjustmentRecords_Company_Vendor");
    }
}

internal sealed class InvoiceCancellationWorkflowRecordConfiguration : IEntityTypeConfiguration<InvoiceCancellationWorkflowRecord>
{
    public void Configure(EntityTypeBuilder<InvoiceCancellationWorkflowRecord> entity)
    {
        entity.ToTable("InvoiceCancellationWorkflowRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_InvoiceCancellationWorkflowRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CancellationReasonCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ReplacementInvoiceFolio).HasMaxLength(50);
        entity.Property(e => e.ReplacementFiscalUuid).HasMaxLength(100);
        entity.Property(e => e.OriginalInvoiceAmount).HasPrecision(18, 4);
        entity.Property(e => e.RecalculatedTripAmount).HasPrecision(18, 4);
        entity.Property(e => e.WorkflowStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CancelledBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CancellationNotes).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceId }).HasDatabaseName("IX_InvoiceCancellationWorkflowRecords_Company_Invoice");
        entity.HasIndex(e => new { e.CompanyId, e.FiscalUuid }).HasDatabaseName("IX_InvoiceCancellationWorkflowRecords_Company_Uuid");
    }
}
