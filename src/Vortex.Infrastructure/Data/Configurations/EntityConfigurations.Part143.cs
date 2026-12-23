using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class AutomatedReportScheduleLegacyExtensionConfiguration : IEntityTypeConfiguration<AutomatedReportScheduleLegacyExtension>
{
    public void Configure(EntityTypeBuilder<AutomatedReportScheduleLegacyExtension> entity)
    {
        entity.ToTable("AutomatedReportScheduleLegacyExtensions", "Analytics");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.AutomatedReportSchedule)
            .WithOne()
            .HasForeignKey<AutomatedReportScheduleLegacyExtension>(e => e.AutomatedReportScheduleId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.VersionTag).HasMaxLength(10).IsRequired();
        entity.Property(e => e.ReportViewType).HasMaxLength(80);
        entity.Property(e => e.SubReportType).HasMaxLength(80);
        entity.Property(e => e.SenderEmail).HasMaxLength(200);
        entity.Property(e => e.MailServerHost).HasMaxLength(150);
        entity.Property(e => e.MailUsername).HasMaxLength(150);
        entity.Property(e => e.MailPasswordSha256).HasMaxLength(128);
        entity.Property(e => e.PortalUsername).HasMaxLength(120);
        entity.Property(e => e.PortalPasswordSha256).HasMaxLength(128);
        entity.Property(e => e.DayMaskFlags).HasMaxLength(40);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => e.AutomatedReportScheduleId).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.VersionTag });
    }
}

internal sealed class AutomatedReportColumnSettingConfiguration : IEntityTypeConfiguration<AutomatedReportColumnSetting>
{
    public void Configure(EntityTypeBuilder<AutomatedReportColumnSetting> entity)
    {
        entity.ToTable("AutomatedReportColumnSettings", "Analytics");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ReportType).HasMaxLength(80).IsRequired();
        entity.Property(e => e.ColumnName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ColumnAlias).HasMaxLength(120);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ScheduleId, e.DisplayOrder });
    }
}

internal sealed class AutomatedReportScheduleSlotConfiguration : IEntityTypeConfiguration<AutomatedReportScheduleSlot>
{
    public void Configure(EntityTypeBuilder<AutomatedReportScheduleSlot> entity)
    {
        entity.ToTable("AutomatedReportScheduleSlots", "Analytics");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.DayOfWeekName).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ScheduleId, e.DayOfWeekName });
    }
}

internal sealed class SupplyRequisitionLegacyExtensionConfiguration : IEntityTypeConfiguration<SupplyRequisitionLegacyExtension>
{
    public void Configure(EntityTypeBuilder<SupplyRequisitionLegacyExtension> entity)
    {
        entity.ToTable("SupplyRequisitionLegacyExtensions", "Procurement");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.SupplyRequisition)
            .WithOne()
            .HasForeignKey<SupplyRequisitionLegacyExtension>(e => e.SupplyRequisitionId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.BaseName).HasMaxLength(150);
        entity.Property(e => e.DestinationType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.DestinationName).HasMaxLength(150);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => e.SupplyRequisitionId).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.BaseId });
    }
}

internal sealed class SupplyRequisitionItemLegacyExtensionConfiguration : IEntityTypeConfiguration<SupplyRequisitionItemLegacyExtension>
{
    public void Configure(EntityTypeBuilder<SupplyRequisitionItemLegacyExtension> entity)
    {
        entity.ToTable("SupplyRequisitionItemLegacyExtensions", "Procurement");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.SupplyRequisitionItem)
            .WithOne()
            .HasForeignKey<SupplyRequisitionItemLegacyExtension>(e => e.SupplyRequisitionItemId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.WarehouseName).HasMaxLength(150);
        entity.Property(e => e.UnitOfMeasureName).HasMaxLength(50);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => e.SupplyRequisitionItemId).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.WarehouseId });
    }
}

internal sealed class SupplyRequisitionAttachmentConfiguration : IEntityTypeConfiguration<SupplyRequisitionAttachment>
{
    public void Configure(EntityTypeBuilder<SupplyRequisitionAttachment> entity)
    {
        entity.ToTable("SupplyRequisitionAttachments", "Procurement");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.SupplyRequisition)
            .WithMany()
            .HasForeignKey(e => e.SupplyRequisitionId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.FileName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.FileExtension).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ContentType).HasMaxLength(120);
        entity.Property(e => e.ContentSha256).HasMaxLength(128);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.SupplyRequisitionId });
    }
}

internal sealed class PersonnelRequisitionLegacyExtensionConfiguration : IEntityTypeConfiguration<PersonnelRequisitionLegacyExtension>
{
    public void Configure(EntityTypeBuilder<PersonnelRequisitionLegacyExtension> entity)
    {
        entity.ToTable("PersonnelRequisitionLegacyExtensions", "Governance");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.PersonnelRequisition)
            .WithOne()
            .HasForeignKey<PersonnelRequisitionLegacyExtension>(e => e.PersonnelRequisitionId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.CandidateReason).HasMaxLength(500);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => e.PersonnelRequisitionId).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.DirectBossEmployeeId });
    }
}

internal sealed class CfdiRetentionLegacyExtensionConfiguration : IEntityTypeConfiguration<CfdiRetentionLegacyExtension>
{
    public void Configure(EntityTypeBuilder<CfdiRetentionLegacyExtension> entity)
    {
        entity.ToTable("CfdiRetentionLegacyExtensions", "BillingCfdi");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.CfdiRetentionPayment)
            .WithOne()
            .HasForeignKey<CfdiRetentionLegacyExtension>(e => e.CfdiRetentionPaymentId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.ShareholderName).HasMaxLength(200);
        entity.Property(e => e.PdfSha256).HasMaxLength(128);
        entity.Property(e => e.CancelledBy).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => e.CfdiRetentionPaymentId).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.ShareholderId });
    }
}

internal sealed class CfdiRetentionPaymentDetailConfiguration : IEntityTypeConfiguration<CfdiRetentionPaymentDetail>
{
    public void Configure(EntityTypeBuilder<CfdiRetentionPaymentDetail> entity)
    {
        entity.ToTable("CfdiRetentionPaymentDetails", "BillingCfdi");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.CfdiRetentionPayment)
            .WithMany()
            .HasForeignKey(e => e.CfdiRetentionPaymentId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.BaseAmount).HasPrecision(18, 2);
        entity.Property(e => e.WithheldAmount).HasPrecision(18, 2);
        entity.Property(e => e.TaxTypeCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.PaymentTypeCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.CfdiRetentionPaymentId });
    }
}

internal sealed class CfdiRetentionDividendComplementConfiguration : IEntityTypeConfiguration<CfdiRetentionDividendComplement>
{
    public void Configure(EntityTypeBuilder<CfdiRetentionDividendComplement> entity)
    {
        entity.ToTable("CfdiRetentionDividendComplements", "BillingCfdi");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.CfdiRetentionPayment)
            .WithOne()
            .HasForeignKey<CfdiRetentionDividendComplement>(e => e.CfdiRetentionPaymentId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.DividendTypeCode).HasMaxLength(10).IsRequired();
        entity.Property(e => e.DistributionSocietyTypeCode).HasMaxLength(30).IsRequired();
        entity.Property(e => e.MexicanWithheldIsrAmount).HasPrecision(18, 2);
        entity.Property(e => e.ForeignWithheldIsrAmount).HasPrecision(18, 2);
        entity.Property(e => e.NationalCreditedIsrAmount).HasPrecision(18, 2);
        entity.Property(e => e.NationalAccumulableDividendAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => e.CfdiRetentionPaymentId).IsUnique();
    }
}

internal sealed class ReturnOrderLegacyExtensionConfiguration : IEntityTypeConfiguration<ReturnOrderLegacyExtension>
{
    public void Configure(EntityTypeBuilder<ReturnOrderLegacyExtension> entity)
    {
        entity.ToTable("ReturnOrderLegacyExtensions", "SpecializedDispatch");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.ReturnTripOrder)
            .WithOne()
            .HasForeignKey<ReturnOrderLegacyExtension>(e => e.ReturnTripOrderId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.DestinationAddress).HasMaxLength(300);
        entity.Property(e => e.DestinationAlias).HasMaxLength(150);
        entity.Property(e => e.ItemCategory).HasMaxLength(30).IsRequired();
        entity.Property(e => e.ReturnedQuantity).HasPrecision(18, 2);
        entity.Property(e => e.ReceiverName).HasMaxLength(150);
        entity.Property(e => e.ReporterName).HasMaxLength(150);
        entity.Property(e => e.ClientAddress).HasMaxLength(300);
        entity.Property(e => e.AgreementAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => e.ReturnTripOrderId).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.ReturnOrderId });
    }
}
