using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class ManeuverInvoiceReconciliationRecordConfiguration : IEntityTypeConfiguration<ManeuverInvoiceReconciliationRecord>
{
    public void Configure(EntityTypeBuilder<ManeuverInvoiceReconciliationRecord> entity)
    {
        entity.ToTable("ManeuverInvoiceReconciliationRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_ManeuverInvoiceReconciliationRecords");
        entity.Property(e => e.InvoiceFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.FiscalUuid).HasMaxLength(64);
        entity.Property(e => e.EconomicNumber).HasMaxLength(40);
        entity.Property(e => e.VendorName).HasMaxLength(160);
        entity.Property(e => e.ManeuverAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.VendorInvoiceId, e.ManeuverVoucherId })
            .HasDatabaseName("IX_ManeuverInvoiceReconciliationRecords_Company_Invoice_Voucher");
    }
}

internal sealed class ConsignmentWarehouseExitInvoiceLinkRecordConfiguration : IEntityTypeConfiguration<ConsignmentWarehouseExitInvoiceLinkRecord>
{
    public void Configure(EntityTypeBuilder<ConsignmentWarehouseExitInvoiceLinkRecord> entity)
    {
        entity.ToTable("ConsignmentWarehouseExitInvoiceLinkRecords", "Warehouse");
        entity.HasKey(e => e.Id).HasName("PK_ConsignmentWarehouseExitInvoiceLinkRecords");
        entity.Property(e => e.InvoiceFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.WarehouseName).HasMaxLength(120);
        entity.Property(e => e.VendorName).HasMaxLength(160);
        entity.Property(e => e.Quantity).HasPrecision(18, 4);
        entity.Property(e => e.ExitAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.VendorInvoiceId, e.WarehouseExitId })
            .HasDatabaseName("IX_ConsignmentWarehouseExitInvoiceLinkRecords_Company_Inv_Exit");
    }
}

internal sealed class YardManeuverVoucherInvoiceLinkRecordConfiguration : IEntityTypeConfiguration<YardManeuverVoucherInvoiceLinkRecord>
{
    public void Configure(EntityTypeBuilder<YardManeuverVoucherInvoiceLinkRecord> entity)
    {
        entity.ToTable("YardManeuverVoucherInvoiceLinkRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_YardManeuverVoucherInvoiceLinkRecords");
        entity.Property(e => e.InvoiceFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ContainerNumber).HasMaxLength(60);
        entity.Property(e => e.VendorName).HasMaxLength(160);
        entity.Property(e => e.VoucherTotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.VendorInvoiceId, e.YardVoucherId })
            .HasDatabaseName("IX_YardManeuverVoucherInvoiceLinkRecords_Company_Inv_Voucher");
    }
}

internal sealed class PermitCarrierTripInvoiceLinkRecordConfiguration : IEntityTypeConfiguration<PermitCarrierTripInvoiceLinkRecord>
{
    public void Configure(EntityTypeBuilder<PermitCarrierTripInvoiceLinkRecord> entity)
    {
        entity.ToTable("PermitCarrierTripInvoiceLinkRecords", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_PermitCarrierTripInvoiceLinkRecords");
        entity.Property(e => e.InvoiceFolio).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ContainerNumber).HasMaxLength(60);
        entity.Property(e => e.CarrierVendorName).HasMaxLength(160);
        entity.Property(e => e.TripTotalAmount).HasPrecision(18, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.VendorInvoiceId, e.TripBitacoraId })
            .HasDatabaseName("IX_PermitCarrierTripInvoiceLinkRecords_Company_Inv_Trip");
    }
}

internal sealed class UserValidationRuleWhatsAppGroupRecordConfiguration : IEntityTypeConfiguration<UserValidationRuleWhatsAppGroupRecord>
{
    public void Configure(EntityTypeBuilder<UserValidationRuleWhatsAppGroupRecord> entity)
    {
        entity.ToTable("UserValidationRuleWhatsAppGroupRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_UserValidationRuleWhatsAppGroupRecords");
        entity.Property(e => e.TargetUsername).HasMaxLength(100).IsRequired();
        entity.Property(e => e.RuleCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.RuleDescription).HasMaxLength(200);
        entity.Property(e => e.WhatsAppGroupId).HasMaxLength(100).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.TargetUserId, e.RuleCode })
            .HasDatabaseName("IX_UserValidationRuleWhatsAppGroupRecords_Company_User_Rule");
    }
}

internal sealed class BeneficiaryCfdiXmlNodeConfigRecordConfiguration : IEntityTypeConfiguration<BeneficiaryCfdiXmlNodeConfigRecord>
{
    public void Configure(EntityTypeBuilder<BeneficiaryCfdiXmlNodeConfigRecord> entity)
    {
        entity.ToTable("BeneficiaryCfdiXmlNodeConfigRecords", "Billing");
        entity.HasKey(e => e.Id).HasName("PK_BeneficiaryCfdiXmlNodeConfigRecords");
        entity.Property(e => e.BeneficiaryName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.BeneficiaryRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.LastChangeAuditLog).HasMaxLength(400);
        entity.Property(e => e.CreatedBy).HasMaxLength(100);
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasIndex(e => new { e.CompanyId, e.BeneficiaryId })
            .HasDatabaseName("IX_BeneficiaryCfdiXmlNodeConfigRecords_Company_Beneficiary");
    }
}
