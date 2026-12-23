using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class UnitTollCardLinkConfiguration : IEntityTypeConfiguration<UnitTollCardLink>
{
    public void Configure(EntityTypeBuilder<UnitTollCardLink> entity)
    {
        entity.ToTable("UnitTollCardLinks", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitTollCardLinks");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<Unit>().WithMany().HasForeignKey(e => e.UnitId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.SupplierName).HasMaxLength(150);
        entity.Property(e => e.CardNumber).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.CardNumber })
            .HasDatabaseName("IX_UnitTollCardLinks_Company_Unit_Card");
    }
}

internal sealed class UnitAdditionalInsuranceRecordConfiguration : IEntityTypeConfiguration<UnitAdditionalInsuranceRecord>
{
    public void Configure(EntityTypeBuilder<UnitAdditionalInsuranceRecord> entity)
    {
        entity.ToTable("UnitAdditionalInsurances", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitAdditionalInsurances");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<Unit>().WithMany().HasForeignKey(e => e.UnitId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.InsuranceCompanyName).HasMaxLength(150);
        entity.Property(e => e.PolicyNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CoverageType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PolicyValueAmount).HasPrecision(18, 2);
        entity.Property(e => e.PolicyValueLabel).HasMaxLength(60);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.PolicyNumber })
            .HasDatabaseName("IX_UnitAdditionalInsurances_Company_Unit_Policy");
    }
}

internal sealed class UnitGpsDeviceDetailRecordConfiguration : IEntityTypeConfiguration<UnitGpsDeviceDetailRecord>
{
    public void Configure(EntityTypeBuilder<UnitGpsDeviceDetailRecord> entity)
    {
        entity.ToTable("UnitGpsDeviceDetails", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitGpsDeviceDetails");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<Unit>().WithMany().HasForeignKey(e => e.UnitId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.GpsType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ProviderCompany).HasMaxLength(120);
        entity.Property(e => e.EquipmentType).HasMaxLength(100);
        entity.Property(e => e.Network).HasMaxLength(60);
        entity.Property(e => e.DeviceId).HasMaxLength(80).IsRequired();
        entity.Property(e => e.SimNumber).HasMaxLength(80);
        entity.Property(e => e.Price).HasPrecision(18, 2);
        entity.Property(e => e.InvoiceNumber).HasMaxLength(80);
        entity.Property(e => e.Observations).HasMaxLength(300);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.DeviceId })
            .HasDatabaseName("IX_UnitGpsDeviceDetails_Company_Unit_DeviceId");
    }
}

internal sealed class UnitSatCargoProductLinkConfiguration : IEntityTypeConfiguration<UnitSatCargoProductLink>
{
    public void Configure(EntityTypeBuilder<UnitSatCargoProductLink> entity)
    {
        entity.ToTable("UnitSatCargoProductLinks", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitSatCargoProductLinks");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<Unit>().WithMany().HasForeignKey(e => e.UnitId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.ClaveSat).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ProductDescription).HasMaxLength(200);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.ClaveSat })
            .HasDatabaseName("IX_UnitSatCargoProductLinks_Company_Unit_ClaveSat");
    }
}

internal sealed class UnitPerformanceCategoryRateRecordConfiguration : IEntityTypeConfiguration<UnitPerformanceCategoryRateRecord>
{
    public void Configure(EntityTypeBuilder<UnitPerformanceCategoryRateRecord> entity)
    {
        entity.ToTable("UnitPerformanceCategoryRates", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitPerformanceCategoryRates");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<Unit>().WithMany().HasForeignKey(e => e.UnitId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.CategoryName).HasMaxLength(120);
        entity.Property(e => e.ExpectedYieldKmPerLiter).HasPrecision(12, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.FuelPerformanceCategoryId })
            .HasDatabaseName("IX_UnitPerformanceCategoryRates_Company_Unit_Category");
    }
}

internal sealed class UnitTravelExpensePolicyRecordConfiguration : IEntityTypeConfiguration<UnitTravelExpensePolicyRecord>
{
    public void Configure(EntityTypeBuilder<UnitTravelExpensePolicyRecord> entity)
    {
        entity.ToTable("UnitTravelExpensePolicies", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitTravelExpensePolicies");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<Unit>().WithMany().HasForeignKey(e => e.UnitId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.UnitEconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.OwnerName).HasMaxLength(150);
        entity.Property(e => e.FuelCardNumber).HasMaxLength(80);
        entity.Property(e => e.ElectronicTagNumber).HasMaxLength(80);
        entity.Property(e => e.DailyAllowanceCapMxn).HasPrecision(18, 2);
        entity.Property(e => e.TollCapMxn).HasPrecision(18, 2);
        entity.Property(e => e.FuelCapMxn).HasPrecision(18, 2);
        entity.Property(e => e.OtherExpenseCapMxn).HasPrecision(18, 2);
        entity.Property(e => e.PolicySummary).HasMaxLength(500);
        entity.Property(e => e.AuthorizedBy).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UnitId }).IsUnique()
            .HasDatabaseName("IX_UnitTravelExpensePolicies_Company_UnitId");
    }
}

internal sealed class UnitTravelExpensePolicyHistoryRecordConfiguration : IEntityTypeConfiguration<UnitTravelExpensePolicyHistoryRecord>
{
    public void Configure(EntityTypeBuilder<UnitTravelExpensePolicyHistoryRecord> entity)
    {
        entity.ToTable("UnitTravelExpensePolicyHistory", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitTravelExpensePolicyHistory");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<UnitTravelExpensePolicyRecord>().WithMany().HasForeignKey(e => e.PolicyId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.ChangeReason).HasMaxLength(200).IsRequired();
        entity.Property(e => e.PreviousPolicySummary).HasMaxLength(500);
        entity.Property(e => e.NewPolicySummary).HasMaxLength(500);
        entity.Property(e => e.PreviousDailyCapMxn).HasPrecision(18, 2);
        entity.Property(e => e.NewDailyCapMxn).HasPrecision(18, 2);
        entity.Property(e => e.RecordedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.PolicyId, e.VersionNumber })
            .HasDatabaseName("IX_UnitTravelExpensePolicyHistory_Company_Policy_Ver");
    }
}
