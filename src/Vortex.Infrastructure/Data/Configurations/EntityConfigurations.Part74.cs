using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ImssAfiliatoryMovementConfiguration : IEntityTypeConfiguration<ImssAfiliatoryMovement>
{
    public void Configure(EntityTypeBuilder<ImssAfiliatoryMovement> entity)
    {
        entity.ToTable("ImssAfiliatoryMovements", "SecurityAndSocialSecurity");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WorkerFullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.EmployerRegistrationNumber).HasMaxLength(20).IsRequired();
        entity.Property(e => e.EmployerRegistrationCheckDigit).HasMaxLength(2).IsRequired();
        entity.Property(e => e.SocialSecurityNumber).HasMaxLength(20).IsRequired();
        entity.Property(e => e.NssCheckDigit).HasMaxLength(2).IsRequired();
        entity.Property(e => e.Curp).HasMaxLength(18).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.MovementType).HasMaxLength(10).IsRequired();
        entity.Property(e => e.IntegratedDailySalary).HasPrecision(18, 4);
        entity.Property(e => e.MedicalUnitClinic).HasMaxLength(10).IsRequired();
        entity.Property(e => e.SubdelegationGuide).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DispmagFormattedLine).HasMaxLength(500);
        entity.Property(e => e.DigitalSignatureHash).HasMaxLength(64).IsRequired();
        entity.Property(e => e.IdseReceiptFolio).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.SocialSecurityNumber, e.MovementDate });
        entity.HasIndex(e => new { e.CompanyId, e.MovementType, e.Status });
    }
}

internal sealed class ImssIdseBatchHeaderConfiguration : IEntityTypeConfiguration<ImssIdseBatchHeader>
{
    public void Configure(EntityTypeBuilder<ImssIdseBatchHeader> entity)
    {
        entity.ToTable("ImssIdseBatchHeaders", "SecurityAndSocialSecurity");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BatchFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BatchMovementType).HasMaxLength(20).IsRequired();
        entity.Property(e => e.TotalSdiSum).HasPrecision(18, 4);
        entity.Property(e => e.DispmagFileName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.FileSha256Checksum).HasMaxLength(64).IsRequired();
        entity.Property(e => e.IdseReceiptFolio).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.BatchFolio }).IsUnique();
    }
}

internal sealed class AppUserSecurityProfileConfiguration : IEntityTypeConfiguration<AppUserSecurityProfile>
{
    public void Configure(EntityTypeBuilder<AppUserSecurityProfile> entity)
    {
        entity.ToTable("AppUserSecurityProfiles", "SecurityAndSocialSecurity");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Username).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Email).HasMaxLength(150).IsRequired();
        entity.Property(e => e.FullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ProfileRole).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PasswordHash).HasMaxLength(256).IsRequired();
        entity.Property(e => e.DepartmentName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.LinkedWorkerId).HasMaxLength(50);
        entity.HasIndex(e => new { e.CompanyId, e.Username }).IsUnique();
    }
}

internal sealed class UserAutomaticReportScheduleConfiguration : IEntityTypeConfiguration<UserAutomaticReportSchedule>
{
    public void Configure(EntityTypeBuilder<UserAutomaticReportSchedule> entity)
    {
        entity.ToTable("UserAutomaticReportSchedules", "SecurityAndSocialSecurity");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Username).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ReportKey).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ReportTitle).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CronExpression).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CronDescription).HasMaxLength(250).IsRequired();
        entity.Property(e => e.OutputFormat).HasMaxLength(20).IsRequired();
        entity.Property(e => e.RecipientEmails).HasMaxLength(500).IsRequired();
        entity.Property(e => e.EventTriggerType).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserId, e.ReportKey });
    }
}

internal sealed class UserOperationalKpiMetricConfiguration : IEntityTypeConfiguration<UserOperationalKpiMetric>
{
    public void Configure(EntityTypeBuilder<UserOperationalKpiMetric> entity)
    {
        entity.ToTable("UserOperationalKpiMetrics", "SecurityAndSocialSecurity");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Username).HasMaxLength(100).IsRequired();
        entity.Property(e => e.MetricCategory).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AverageProcessingTimeMinutes).HasPrecision(10, 2);
        entity.Property(e => e.SlaComplianceRatePercentage).HasPrecision(5, 2);
        entity.Property(e => e.EvaluationPeriod).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserId, e.EvaluationPeriod });
    }
}

internal sealed class GenericReportExecutionLogConfiguration : IEntityTypeConfiguration<GenericReportExecutionLog>
{
    public void Configure(EntityTypeBuilder<GenericReportExecutionLog> entity)
    {
        entity.ToTable("GenericReportExecutionLogs", "SecurityAndSocialSecurity");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReportKey).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ReportName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ExecutedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.OutputFormat).HasMaxLength(20).IsRequired();
        entity.Property(e => e.DocumentSha256Hash).HasMaxLength(64).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ReportKey, e.ExecutedAtUtc });
    }
}

internal sealed class CommercialCreditDebitNoteConfiguration : IEntityTypeConfiguration<CommercialCreditDebitNote>
{
    public void Configure(EntityTypeBuilder<CommercialCreditDebitNote> entity)
    {
        entity.ToTable("CommercialCreditDebitNotes", "BillingAndSat");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.NoteType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CustomerRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.CustomerBusinessName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.RelatedInvoiceUuid).HasMaxLength(36).IsRequired();
        entity.Property(e => e.CfdiRelationType).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Subtotal).HasPrecision(18, 2);
        entity.Property(e => e.TaxVatAmount).HasPrecision(18, 2);
        entity.Property(e => e.TaxRetentionAmount).HasPrecision(18, 2);
        entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.DigitalSealSha256).HasMaxLength(64).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Folio }).IsUnique();
    }
}

internal sealed class BillingConceptCatalogItemConfiguration : IEntityTypeConfiguration<BillingConceptCatalogItem>
{
    public void Configure(EntityTypeBuilder<BillingConceptCatalogItem> entity)
    {
        entity.ToTable("BillingConceptCatalogItems", "BillingAndSat");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ConceptCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ConceptName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ConceptGroupName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SatProductServiceCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SatUnitCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.DefaultUnitPrice).HasPrecision(18, 2);
        entity.Property(e => e.VatRate).HasPrecision(6, 4);
        entity.Property(e => e.VatRetentionRate).HasPrecision(6, 4);
        entity.HasIndex(e => new { e.CompanyId, e.ConceptCode });
    }
}

internal sealed class SatPaymentMethodTermConfiguration : IEntityTypeConfiguration<SatPaymentMethodTerm>
{
    public void Configure(EntityTypeBuilder<SatPaymentMethodTerm> entity)
    {
        entity.ToTable("SatPaymentMethodTerms", "BillingAndSat");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TermType).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Code, e.TermType });
    }
}

internal sealed class ClientBillingSchedulePolicyConfiguration : IEntityTypeConfiguration<ClientBillingSchedulePolicy>
{
    public void Configure(EntityTypeBuilder<ClientBillingSchedulePolicy> entity)
    {
        entity.ToTable("ClientBillingSchedulePolicies", "BillingAndSat");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CustomerRfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.CustomerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.BillingFrequency).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId });
    }
}

internal sealed class FiscalCancellationNoticeConfiguration : IEntityTypeConfiguration<FiscalCancellationNotice>
{
    public void Configure(EntityTypeBuilder<FiscalCancellationNotice> entity)
    {
        entity.ToTable("FiscalCancellationNotices", "BillingAndSat");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.DocumentUuid).HasMaxLength(36).IsRequired();
        entity.Property(e => e.DocumentFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DocumentType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CancellationReasonSatCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CancellationStatus).HasMaxLength(50).IsRequired();
        entity.Property(e => e.RequestedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.DigitalSignatureHash).HasMaxLength(64).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.DocumentUuid });
    }
}

internal sealed class InvoiceComplementAttachmentRecordConfiguration : IEntityTypeConfiguration<InvoiceComplementAttachmentRecord>
{
    public void Configure(EntityTypeBuilder<InvoiceComplementAttachmentRecord> entity)
    {
        entity.ToTable("InvoiceComplementAttachmentRecords", "BillingAndSat");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.InvoiceUuid).HasMaxLength(36).IsRequired();
        entity.Property(e => e.InvoiceFolio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ComplementType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AmountApplied).HasPrecision(18, 2);
        entity.Property(e => e.Currency).HasMaxLength(10).IsRequired();
        entity.Property(e => e.AttachedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceUuid });
    }
}

internal sealed class WorkshopWorkOrderConfiguration : IEntityTypeConfiguration<WorkshopWorkOrder>
{
    public void Configure(EntityTypeBuilder<WorkshopWorkOrder> entity)
    {
        entity.ToTable("WorkshopWorkOrders", "MaintenanceAndWarehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WorkOrderNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.UnitCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.WorkOrderType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Priority).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TotalLaborCost).HasPrecision(18, 2);
        entity.Property(e => e.TotalPartsCost).HasPrecision(18, 2);
        entity.Property(e => e.TotalCost).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.WorkOrderNumber }).IsUnique();
    }
}

internal sealed class WorkOrderPartRequisitionConfiguration : IEntityTypeConfiguration<WorkOrderPartRequisition>
{
    public void Configure(EntityTypeBuilder<WorkOrderPartRequisition> entity)
    {
        entity.ToTable("WorkOrderPartRequisitions", "MaintenanceAndWarehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ProductCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PartDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.QuantityRequested).HasPrecision(18, 4);
        entity.Property(e => e.QuantityDispatched).HasPrecision(18, 4);
        entity.Property(e => e.UnitCost).HasPrecision(18, 2);
        entity.Property(e => e.TotalCost).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.WorkOrderId });
    }
}

internal sealed class MechanicLaborActionConfiguration : IEntityTypeConfiguration<MechanicLaborAction>
{
    public void Configure(EntityTypeBuilder<MechanicLaborAction> entity)
    {
        entity.ToTable("MechanicLaborActions", "MaintenanceAndWarehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MechanicName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ActionDescription).HasMaxLength(300).IsRequired();
        entity.Property(e => e.Category).HasMaxLength(30).IsRequired();
        entity.Property(e => e.HoursSpent).HasPrecision(18, 2);
        entity.Property(e => e.HourlyRate).HasPrecision(18, 2);
        entity.Property(e => e.TotalLaborAmount).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.WorkOrderId });
    }
}

internal sealed class WarehouseStorageLocationConfiguration : IEntityTypeConfiguration<WarehouseStorageLocation>
{
    public void Configure(EntityTypeBuilder<WarehouseStorageLocation> entity)
    {
        entity.ToTable("WarehouseStorageLocations", "MaintenanceAndWarehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WarehouseCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.WarehouseName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Aisle).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Rack).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Shelf).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Bin).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CapacityVolumeM3).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseCode });
    }
}

internal sealed class CatalogPartProductItemConfiguration : IEntityTypeConfiguration<CatalogPartProductItem>
{
    public void Configure(EntityTypeBuilder<CatalogPartProductItem> entity)
    {
        entity.ToTable("CatalogPartProductItems", "MaintenanceAndWarehouse");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PartCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PartName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.BrandName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.SatProductServiceCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SatUnitCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.CurrentStock).HasPrecision(18, 4);
        entity.Property(e => e.MinimumStock).HasPrecision(18, 4);
        entity.Property(e => e.ReorderPoint).HasPrecision(18, 4);
        entity.Property(e => e.UnitCost).HasPrecision(18, 2);
        entity.Property(e => e.SalePrice).HasPrecision(18, 2);
        entity.HasIndex(e => new { e.CompanyId, e.PartCode }).IsUnique();
    }
}
