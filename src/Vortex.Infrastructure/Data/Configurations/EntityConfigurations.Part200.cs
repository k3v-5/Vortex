using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class UserDynamicWebControlRuleConfigRecordConfiguration : IEntityTypeConfiguration<UserDynamicWebControlRuleConfigRecord>
{
    public void Configure(EntityTypeBuilder<UserDynamicWebControlRuleConfigRecord> entity)
    {
        entity.ToTable("UserDynamicWebControlRuleConfigRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_UserDynamicWebControlRuleConfigRecords");
        entity.Property(e => e.TargetUserLogin).IsRequired().HasMaxLength(100);
        entity.Property(e => e.Module).IsRequired().HasMaxLength(120);
        entity.Property(e => e.SubModule).HasMaxLength(120);
        entity.Property(e => e.ComponentType).IsRequired().HasMaxLength(80);
        entity.Property(e => e.ComponentId).IsRequired().HasMaxLength(120);
        entity.Property(e => e.ComponentProperty).IsRequired().HasMaxLength(80);
        entity.Property(e => e.PropertyDataType).IsRequired().HasMaxLength(20);
        entity.Property(e => e.ComponentValue).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.TargetUserId, e.Module, e.ComponentId })
            .HasDatabaseName("IX_UserDynamicWebControlRuleConfigRecords_CompanyUserModule");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CompanyDownloadFileNamePolicyRecordConfiguration : IEntityTypeConfiguration<CompanyDownloadFileNamePolicyRecord>
{
    public void Configure(EntityTypeBuilder<CompanyDownloadFileNamePolicyRecord> entity)
    {
        entity.ToTable("CompanyDownloadFileNamePolicyRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_CompanyDownloadFileNamePolicyRecords");
        entity.Property(e => e.InvoiceFileName).HasMaxLength(200);
        entity.Property(e => e.CreditNoteFileName).HasMaxLength(200);
        entity.Property(e => e.DebitNoteFileName).HasMaxLength(200);
        entity.Property(e => e.PaymentsFileName).HasMaxLength(200);
        entity.Property(e => e.ActiveBillingReportFileName).HasMaxLength(200);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => e.CompanyId).HasDatabaseName("IX_CompanyDownloadFileNamePolicyRecords_CompanyId");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CompanyDynamicDocumentFileNameRecordConfiguration : IEntityTypeConfiguration<CompanyDynamicDocumentFileNameRecord>
{
    public void Configure(EntityTypeBuilder<CompanyDynamicDocumentFileNameRecord> entity)
    {
        entity.ToTable("CompanyDynamicDocumentFileNameRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_CompanyDynamicDocumentFileNameRecords");
        entity.Property(e => e.DocumentName).IsRequired().HasMaxLength(150);
        entity.Property(e => e.KeywordType).IsRequired().HasMaxLength(60);
        entity.Property(e => e.FileNamePattern).HasMaxLength(200);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.DocumentId })
            .HasDatabaseName("IX_CompanyDynamicDocumentFileNameRecords_CompanyDoc");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class FuelChargeConfirmationRecordConfiguration : IEntityTypeConfiguration<FuelChargeConfirmationRecord>
{
    public void Configure(EntityTypeBuilder<FuelChargeConfirmationRecord> entity)
    {
        entity.ToTable("FuelChargeConfirmationRecords", "FuelManagement");
        entity.HasKey(e => e.Id).HasName("PK_FuelChargeConfirmationRecords");
        entity.Property(e => e.FuelType).IsRequired().HasMaxLength(20);
        entity.Property(e => e.UnitNumber).IsRequired().HasMaxLength(60);
        entity.Property(e => e.OperatorName).HasMaxLength(150);
        entity.Property(e => e.OdometerOrHourmeter).HasPrecision(18, 4);
        entity.Property(e => e.VoucherLiters).HasPrecision(18, 4);
        entity.Property(e => e.DieselPumpLiters).HasPrecision(18, 4);
        entity.Property(e => e.DieselUnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.DieselSubtotal).HasPrecision(18, 4);
        entity.Property(e => e.UreaLiters).HasPrecision(18, 4);
        entity.Property(e => e.UreaUnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.GasLiters).HasPrecision(18, 4);
        entity.Property(e => e.GasUnitPrice).HasPrecision(18, 4);
        entity.Property(e => e.TotalChargeAmount).HasPrecision(18, 4);
        entity.Property(e => e.TicketNumber).HasMaxLength(80);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.VoucherId, e.ChargeDateUtc })
            .HasDatabaseName("IX_FuelChargeConfirmationRecords_CompanyVoucherDate");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class WorkshopAppointmentConfirmationRecordConfiguration : IEntityTypeConfiguration<WorkshopAppointmentConfirmationRecord>
{
    public void Configure(EntityTypeBuilder<WorkshopAppointmentConfirmationRecord> entity)
    {
        entity.ToTable("WorkshopAppointmentConfirmationRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_WorkshopAppointmentConfirmationRecords");
        entity.Property(e => e.AppointmentFolio).IsRequired().HasMaxLength(60);
        entity.Property(e => e.UnitNumber).IsRequired().HasMaxLength(60);
        entity.Property(e => e.WorkshopName).IsRequired().HasMaxLength(150);
        entity.Property(e => e.Status).IsRequired().HasMaxLength(30);
        entity.Property(e => e.ConfirmedOrRejectedBy).HasMaxLength(100);
        entity.Property(e => e.Notes).HasMaxLength(400);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Status, e.ScheduledDateUtc })
            .HasDatabaseName("IX_WorkshopAppointmentConfirmationRecords_CompanyStatusDate");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class MixturePreparationConfirmationRecordConfiguration : IEntityTypeConfiguration<MixturePreparationConfirmationRecord>
{
    public void Configure(EntityTypeBuilder<MixturePreparationConfirmationRecord> entity)
    {
        entity.ToTable("MixturePreparationConfirmationRecords", "Warehouse");
        entity.HasKey(e => e.Id).HasName("PK_MixturePreparationConfirmationRecords");
        entity.Property(e => e.MixtureFolio).IsRequired().HasMaxLength(60);
        entity.Property(e => e.FormulaPreparer).IsRequired().HasMaxLength(150);
        entity.Property(e => e.ScheduledQuantity).HasPrecision(18, 4);
        entity.Property(e => e.ConfirmedQuantity).HasPrecision(18, 4);
        entity.Property(e => e.Status).IsRequired().HasMaxLength(30);
        entity.Property(e => e.FinalizedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.MixtureFolio })
            .HasDatabaseName("IX_MixturePreparationConfirmationRecords_CompanyFolio");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SupplierPaymentConfirmationRecordConfiguration : IEntityTypeConfiguration<SupplierPaymentConfirmationRecord>
{
    public void Configure(EntityTypeBuilder<SupplierPaymentConfirmationRecord> entity)
    {
        entity.ToTable("SupplierPaymentConfirmationRecords", "Treasury");
        entity.HasKey(e => e.Id).HasName("PK_SupplierPaymentConfirmationRecords");
        entity.Property(e => e.PurchaseOrderNumber).HasMaxLength(60);
        entity.Property(e => e.SupplierName).IsRequired().HasMaxLength(200);
        entity.Property(e => e.FiscalUuid).HasMaxLength(64);
        entity.Property(e => e.Series).HasMaxLength(30);
        entity.Property(e => e.InvoiceNumber).IsRequired().HasMaxLength(60);
        entity.Property(e => e.Status).IsRequired().HasMaxLength(30);
        entity.Property(e => e.CurrencyCode).IsRequired().HasMaxLength(10);
        entity.Property(e => e.Subtotal).HasPrecision(18, 4);
        entity.Property(e => e.TransferredTaxAmount).HasPrecision(18, 4);
        entity.Property(e => e.WithheldTaxAmount).HasPrecision(18, 4);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.PaidAmount).HasPrecision(18, 4);
        entity.Property(e => e.BalanceAmount).HasPrecision(18, 4);
        entity.Property(e => e.Reference).HasMaxLength(150);
        entity.Property(e => e.ExpenseConcept).HasMaxLength(200);
        entity.Property(e => e.DynamicTaxesJson).HasMaxLength(2000);
        entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceDateUtc, e.BalanceAmount })
            .HasDatabaseName("IX_SupplierPaymentConfirmationRecords_CompanyDateBalance");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
