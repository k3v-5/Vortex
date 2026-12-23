using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class BusinessSubLineLegacyRecordConfiguration : IEntityTypeConfiguration<BusinessSubLineLegacyRecord>
{
    public void Configure(EntityTypeBuilder<BusinessSubLineLegacyRecord> entity)
    {
        entity.ToTable("BusinessSubLineLegacies", "Master");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.TelecomBusinessLine).WithMany().HasForeignKey(e => e.TelecomBusinessLineId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.OwnerName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.BusinessLineName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SubLineName).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SystemComments).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.TelecomBusinessLineId, e.SubLineName });
    }
}

internal sealed class BeneficiaryBranchLegacyProfileConfiguration : IEntityTypeConfiguration<BeneficiaryBranchLegacyProfile>
{
    public void Configure(EntityTypeBuilder<BeneficiaryBranchLegacyProfile> entity)
    {
        entity.ToTable("BeneficiaryBranchLegacyProfiles", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.BeneficiaryBranch).WithOne().HasForeignKey<BeneficiaryBranchLegacyProfile>(e => e.BeneficiaryBranchId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.TaxId).HasMaxLength(20);
        entity.Property(e => e.Country).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Municipality).HasMaxLength(120);
        entity.Property(e => e.Neighborhood).HasMaxLength(150);
        entity.Property(e => e.Street).HasMaxLength(200);
        entity.Property(e => e.ExternalNumber).HasMaxLength(30);
        entity.Property(e => e.InternalNumber).HasMaxLength(30);
        entity.Property(e => e.PostalCode).HasMaxLength(15);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => e.BeneficiaryBranchId).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.TaxId });
    }
}

internal sealed class BeneficiaryBranchAccountingAccountConfiguration : IEntityTypeConfiguration<BeneficiaryBranchAccountingAccount>
{
    public void Configure(EntityTypeBuilder<BeneficiaryBranchAccountingAccount> entity)
    {
        entity.ToTable("BeneficiaryBranchAccountingAccounts", "AccountsPayable");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.BeneficiaryBranch).WithMany().HasForeignKey(e => e.BeneficiaryBranchId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.AccountingAccount).WithMany().HasForeignKey(e => e.AccountingAccountId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.AccountTypeName).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Currency).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.BeneficiaryBranchId, e.AccountTypeId, e.Currency });
    }
}

internal sealed class RequisitionFulfillmentStagingRecordConfiguration : IEntityTypeConfiguration<RequisitionFulfillmentStagingRecord>
{
    public void Configure(EntityTypeBuilder<RequisitionFulfillmentStagingRecord> entity)
    {
        entity.ToTable("RequisitionFulfillmentStagings", "Procurement");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.StagingToken).HasMaxLength(40).IsRequired();
        entity.Property(e => e.QuantityToDispatch).HasColumnType("decimal(18,4)");
        entity.Property(e => e.SerialNumbersCsv).HasMaxLength(1000);
        entity.HasIndex(e => new { e.CompanyId, e.StagingToken }).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.RequisitionId, e.RequisitionItemId });
    }
}

internal sealed class RequisitionFulfillmentDispatchRecordConfiguration : IEntityTypeConfiguration<RequisitionFulfillmentDispatchRecord>
{
    public void Configure(EntityTypeBuilder<RequisitionFulfillmentDispatchRecord> entity)
    {
        entity.ToTable("RequisitionFulfillmentDispatches", "Procurement");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.WarehouseName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ItemDescription).HasMaxLength(200).IsRequired();
        entity.Property(e => e.QuantityDispatched).HasColumnType("decimal(18,4)");
        entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
        entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
        entity.Property(e => e.SerialNumbersCsv).HasMaxLength(1000);
        entity.Property(e => e.DispatchedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(400);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.RequisitionId, e.RequisitionItemId });
    }
}

internal sealed class TirePatchRepairTypeCatalogItemConfiguration : IEntityTypeConfiguration<TirePatchRepairTypeCatalogItem>
{
    public void Configure(EntityTypeBuilder<TirePatchRepairTypeCatalogItem> entity)
    {
        entity.ToTable("TirePatchRepairTypes", "TireLifecycle");
        entity.HasKey(e => e.Id);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Name).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250);
        entity.Property(e => e.DefaultCost).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Name });
    }
}

internal sealed class TireRoadsideLegacyExtensionConfiguration : IEntityTypeConfiguration<TireRoadsideLegacyExtension>
{
    public void Configure(EntityTypeBuilder<TireRoadsideLegacyExtension> entity)
    {
        entity.ToTable("TireRoadsideLegacyExtensions", "TireLifecycle");
        entity.HasKey(e => e.Id);
        entity.HasOne(e => e.TireRoadsideEmergencyService).WithOne().HasForeignKey<TireRoadsideLegacyExtension>(e => e.TireRoadsideEmergencyServiceId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.RepairTypeCatalogItem).WithMany().HasForeignKey(e => e.RepairTypeCatalogId).OnDelete(DeleteBehavior.SetNull);
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Cost).HasColumnType("decimal(18,2)");
        entity.Property(e => e.EvidenceFileName).HasMaxLength(200);
        entity.Property(e => e.EvidenceContentBase64).HasMaxLength(4000);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.HasIndex(e => e.TireRoadsideEmergencyServiceId).IsUnique();
        entity.HasIndex(e => new { e.CompanyId, e.SupplierId, e.OperatorId });
    }
}
