using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ClientStampingRequirementRecordConfiguration : IEntityTypeConfiguration<ClientStampingRequirementRecord>
{
    public void Configure(EntityTypeBuilder<ClientStampingRequirementRecord> entity)
    {
        entity.ToTable("ClientStampingRequirementRecords", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(80).IsRequired();
        entity.Property(e => e.BeneficiarySubType).HasMaxLength(120).IsRequired();
        entity.Property(e => e.AddendaCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CustomerId });
    }
}

internal sealed class CxpInvoiceReferenceRecordConfiguration : IEntityTypeConfiguration<CxpInvoiceReferenceRecord>
{
    public void Configure(EntityTypeBuilder<CxpInvoiceReferenceRecord> entity)
    {
        entity.ToTable("CxpInvoiceReferenceRecords", "Billing");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReferenceCode).HasMaxLength(120).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(80).IsRequired();
        entity.Property(e => e.DocumentKind).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PaymentMethodCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.IsPayableCxp, e.ReferenceCode })
            .HasDatabaseName("IX_CxpInvoiceRefs_Company_Payable_Ref");
    }
}

internal sealed class UserAccessPortalRequestConfiguration : IEntityTypeConfiguration<UserAccessPortalRequest>
{
    public void Configure(EntityTypeBuilder<UserAccessPortalRequest> entity)
    {
        entity.ToTable("UserAccessPortalRequests", "Security");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UserNameOrEmail).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(80).IsRequired();
        entity.Property(e => e.RequestKind).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserNameOrEmail });
    }
}

internal sealed class DocumentScaleIsoRecordConfiguration : IEntityTypeConfiguration<DocumentScaleIsoRecord>
{
    public void Configure(EntityTypeBuilder<DocumentScaleIsoRecord> entity)
    {
        entity.ToTable("DocumentScaleIsoRecords", "QualityAndCompliance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ReferenceFolio).HasMaxLength(80).IsRequired();
        entity.Property(e => e.RecordKind).HasMaxLength(80).IsRequired();
        entity.Property(e => e.WeightKg).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ReferenceFolio });
    }
}

internal sealed class WorkOrderInvoiceLinkConfiguration : IEntityTypeConfiguration<WorkOrderInvoiceLink>
{
    public void Configure(EntityTypeBuilder<WorkOrderInvoiceLink> entity)
    {
        entity.ToTable("WorkOrderInvoiceLinks", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.WorkOrderFolio).HasMaxLength(80).IsRequired();
        entity.Property(e => e.LinkAction).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(500).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.WorkOrderId, e.InvoiceOrCxpId })
            .HasDatabaseName("IX_WorkOrderInvoiceLinks_Comp_Wo_Inv");
    }
}

internal sealed class PurchaseOrderDispatchLogConfiguration : IEntityTypeConfiguration<PurchaseOrderDispatchLog>
{
    public void Configure(EntityTypeBuilder<PurchaseOrderDispatchLog> entity)
    {
        entity.ToTable("PurchaseOrderDispatchLogs", "Workshop");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PurchaseOrderFolio).HasMaxLength(80).IsRequired();
        entity.Property(e => e.DispatchCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.RecipientEmail).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.PurchaseOrderId });
    }
}

internal sealed class WorkerStampingControlRecordConfiguration : IEntityTypeConfiguration<WorkerStampingControlRecord>
{
    public void Configure(EntityTypeBuilder<WorkerStampingControlRecord> entity)
    {
        entity.ToTable("WorkerStampingControlRecords", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Folio).HasMaxLength(80).IsRequired();
        entity.Property(e => e.ActionKind).HasMaxLength(80).IsRequired();
        entity.Property(e => e.NewIntegratedDailySalary).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId });
    }
}
