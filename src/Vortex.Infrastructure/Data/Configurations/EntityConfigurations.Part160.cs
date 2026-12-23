using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class UnitAccessoryAssignmentHeaderConfiguration : IEntityTypeConfiguration<UnitAccessoryAssignmentHeader>
{
    public void Configure(EntityTypeBuilder<UnitAccessoryAssignmentHeader> entity)
    {
        entity.ToTable("UnitAccessoryAssignmentHeaders", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitAccessoryAssignmentHeaders");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<Unit>().WithMany().HasForeignKey(e => e.UnitId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.LoanExitType).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.Status })
            .HasDatabaseName("IX_UnitAccessoryAssignmentHeaders_Company_Unit_Status");
    }
}

internal sealed class UnitAccessoryAssignmentItemConfiguration : IEntityTypeConfiguration<UnitAccessoryAssignmentItem>
{
    public void Configure(EntityTypeBuilder<UnitAccessoryAssignmentItem> entity)
    {
        entity.ToTable("UnitAccessoryAssignmentItems", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitAccessoryAssignmentItems");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<UnitAccessoryAssignmentHeader>().WithMany().HasForeignKey(e => e.HeaderId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.ArticleCode).HasMaxLength(60).IsRequired();
        entity.Property(e => e.ArticleName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ProcessStatus).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ProcessToken).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.HeaderId, e.ArticleId })
            .HasDatabaseName("IX_UnitAccessoryAssignmentItems_Company_Header_Article");
    }
}

internal sealed class UnitAccessoryAssignmentHistoryLogConfiguration : IEntityTypeConfiguration<UnitAccessoryAssignmentHistoryLog>
{
    public void Configure(EntityTypeBuilder<UnitAccessoryAssignmentHistoryLog> entity)
    {
        entity.ToTable("UnitAccessoryAssignmentHistoryLogs", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitAccessoryAssignmentHistoryLogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<UnitAccessoryAssignmentHeader>().WithMany().HasForeignKey(e => e.HeaderId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.ProcessStage).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ProcessToken).HasMaxLength(100).IsRequired();
        entity.Property(e => e.RecordedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.HeaderId, e.SnapshotAtUtc })
            .HasDatabaseName("IX_UnitAccessoryAssignmentHistoryLogs_Company_Header_Date");
    }
}

internal sealed class LegacyMeasurementUnitRecordConfiguration : IEntityTypeConfiguration<LegacyMeasurementUnitRecord>
{
    public void Configure(EntityTypeBuilder<LegacyMeasurementUnitRecord> entity)
    {
        entity.ToTable("LegacyMeasurementUnits", "Master");
        entity.HasKey(e => e.Id).HasName("PK_LegacyMeasurementUnits");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).IsRequired(false).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Code })
            .HasDatabaseName("IX_LegacyMeasurementUnits_Company_Code");
    }
}

internal sealed class ForeignUnitLegacyCatalogRecordConfiguration : IEntityTypeConfiguration<ForeignUnitLegacyCatalogRecord>
{
    public void Configure(EntityTypeBuilder<ForeignUnitLegacyCatalogRecord> entity)
    {
        entity.ToTable("ForeignUnitLegacyCatalogs", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_ForeignUnitLegacyCatalogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.BrandName).HasMaxLength(80);
        entity.Property(e => e.ModelName).HasMaxLength(80);
        entity.Property(e => e.ModelYear).HasMaxLength(15);
        entity.Property(e => e.Vin).HasMaxLength(50);
        entity.Property(e => e.FrontPlate).HasMaxLength(30);
        entity.Property(e => e.AssetType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.VehicleType).HasMaxLength(60).IsRequired();
        entity.Property(e => e.UnitSubType).HasMaxLength(80);
        entity.Property(e => e.TrailerSize).HasMaxLength(40);
        entity.Property(e => e.HourMeter).HasPrecision(18, 2);
        entity.Property(e => e.OriginState).HasMaxLength(80);
        entity.Property(e => e.AmericanCarrierLineName).HasMaxLength(150);
        entity.Property(e => e.SctConfiguration).HasMaxLength(30).IsRequired();
        entity.Property(e => e.UsDotNumber).HasMaxLength(50);
        entity.Property(e => e.McNumber).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.EconomicNumber })
            .HasDatabaseName("IX_ForeignUnitLegacyCatalogs_Company_EconomicNumber");
    }
}

internal sealed class UnitLegacyExtendedProfileConfiguration : IEntityTypeConfiguration<UnitLegacyExtendedProfile>
{
    public void Configure(EntityTypeBuilder<UnitLegacyExtendedProfile> entity)
    {
        entity.ToTable("UnitLegacyExtendedProfiles", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitLegacyExtendedProfiles");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<Unit>().WithMany().HasForeignKey(e => e.UnitId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.UnitSubType).HasMaxLength(80);
        entity.Property(e => e.UnitCategory).HasMaxLength(80);
        entity.Property(e => e.OwnerName).HasMaxLength(150);
        entity.Property(e => e.FuelType).HasMaxLength(50);
        entity.Property(e => e.MeasurementDevice).HasMaxLength(100);
        entity.Property(e => e.ValeCategory).HasMaxLength(80);
        entity.Property(e => e.FuelYieldCategory).HasMaxLength(80);
        entity.Property(e => e.InsuranceInciso).HasMaxLength(80);
        entity.Property(e => e.LeaseAmount).HasPrecision(18, 2);
        entity.Property(e => e.LeaseCurrency).HasMaxLength(10);
        entity.Property(e => e.MonthlyDepreciationPct).HasPrecision(8, 4);
        entity.Property(e => e.RemainingDepreciableAmount).HasPrecision(18, 2);
        entity.Property(e => e.PreviousOperationalStatus).HasMaxLength(40).IsRequired();
        entity.Property(e => e.OxxoGasCode).HasMaxLength(60);
        entity.Property(e => e.MontoroCode).HasMaxLength(60);
        entity.Property(e => e.ExternalCopilotGpsId).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UnitId }).IsUnique()
            .HasDatabaseName("IX_UnitLegacyExtendedProfiles_Company_UnitId");
    }
}
