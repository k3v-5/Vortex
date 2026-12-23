using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TrailerExchangeUnitCatalogConfiguration : IEntityTypeConfiguration<TrailerExchangeUnitCatalog>
{
    public void Configure(EntityTypeBuilder<TrailerExchangeUnitCatalog> entity)
    {
        entity.ToTable("TrailerExchangeUnitCatalogs", "Operations");
        entity.HasKey(e => e.Id).HasName("PK_TrailerExchangeUnitCatalogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.UnitTypeName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ExchangeCategory).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Notes).HasMaxLength(300);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ExchangeCategory, e.UnitTypeName })
            .HasDatabaseName("IX_TrailerExchangeUnitCatalogs_Company_Category_Type");
    }
}

internal sealed class UnitMasterCirculationAndPortProfileConfiguration : IEntityTypeConfiguration<UnitMasterCirculationAndPortProfile>
{
    public void Configure(EntityTypeBuilder<UnitMasterCirculationAndPortProfile> entity)
    {
        entity.ToTable("UnitMasterCirculationProfiles", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitMasterCirculationProfiles");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<Unit>().WithMany().HasForeignKey(e => e.UnitId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.StructureCode).HasMaxLength(30);
        entity.Property(e => e.MeasurementEquipment).HasMaxLength(50);
        entity.Property(e => e.ReserveDieselLiters).HasPrecision(12, 2);
        entity.Property(e => e.TenenciaNumber).HasMaxLength(40);
        entity.Property(e => e.TenenciaAmount).HasPrecision(18, 2);
        entity.Property(e => e.CirculationCardNumber).HasMaxLength(50);
        entity.Property(e => e.TransponderNumber).HasMaxLength(40);
        entity.Property(e => e.TransponderPlace).HasMaxLength(80);
        entity.Property(e => e.ManzanilloPortRegNumber).HasMaxLength(40);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UnitId }).IsUnique()
            .HasDatabaseName("IX_UnitMasterCirculationProfiles_Company_Unit");
    }
}

internal sealed class UnitMasterFinancialAndInsuranceProfileConfiguration : IEntityTypeConfiguration<UnitMasterFinancialAndInsuranceProfile>
{
    public void Configure(EntityTypeBuilder<UnitMasterFinancialAndInsuranceProfile> entity)
    {
        entity.ToTable("UnitMasterFinancialProfiles", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitMasterFinancialProfiles");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<Unit>().WithMany().HasForeignKey(e => e.UnitId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.InvoiceNumber).HasMaxLength(40);
        entity.Property(e => e.InvoiceAmount).HasPrecision(18, 2);
        entity.Property(e => e.InsuranceCoverage).HasMaxLength(40);
        entity.Property(e => e.PolicyEndorsement).HasMaxLength(40);
        entity.Property(e => e.DeductibleRcAmount).HasPrecision(18, 2);
        entity.Property(e => e.DeductibleTruckAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UnitId }).IsUnique()
            .HasDatabaseName("IX_UnitMasterFinancialProfiles_Company_Unit");
    }
}

internal sealed class UnitPeriodicVerificationRecordConfiguration : IEntityTypeConfiguration<UnitPeriodicVerificationRecord>
{
    public void Configure(EntityTypeBuilder<UnitPeriodicVerificationRecord> entity)
    {
        entity.ToTable("UnitPeriodicVerifications", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitPeriodicVerifications");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<Unit>().WithMany().HasForeignKey(e => e.UnitId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.VerificationCategory).HasMaxLength(30).IsRequired();
        entity.Property(e => e.PeriodLabel).HasMaxLength(40);
        entity.Property(e => e.CertificateOrFolioNumber).HasMaxLength(40);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.VerificationCategory, e.PeriodNumber })
            .IsUnique()
            .HasDatabaseName("IX_UnitPeriodicVerifications_Company_Unit_Category_Period");
    }
}

internal sealed class UnitLandfillAndFuelProfileConfiguration : IEntityTypeConfiguration<UnitLandfillAndFuelProfile>
{
    public void Configure(EntityTypeBuilder<UnitLandfillAndFuelProfile> entity)
    {
        entity.ToTable("UnitLandfillAndFuelProfiles", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitLandfillAndFuelProfiles");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<Unit>().WithMany().HasForeignKey(e => e.UnitId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.LandfillPermitCode).HasMaxLength(50);
        entity.Property(e => e.BajaType).HasMaxLength(50);
        entity.Property(e => e.BajaComment).HasMaxLength(250);
        entity.Property(e => e.ModelName).HasMaxLength(60);
        entity.Property(e => e.ColorName).HasMaxLength(40);
        entity.Property(e => e.Observations).HasMaxLength(300);
        entity.Property(e => e.LoadedFuelEfficiencyKmL).HasPrecision(12, 4);
        entity.Property(e => e.EmptyFuelEfficiencyKmL).HasPrecision(12, 4);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UnitId }).IsUnique()
            .HasDatabaseName("IX_UnitLandfillAndFuelProfiles_Company_Unit");
    }
}

internal sealed class UniformSizeConfigurationCatalogConfiguration : IEntityTypeConfiguration<UniformSizeConfigurationCatalog>
{
    public void Configure(EntityTypeBuilder<UniformSizeConfigurationCatalog> entity)
    {
        entity.ToTable("UniformSizeConfigurations", "EmployeeUniform");
        entity.HasKey(e => e.Id).HasName("PK_UniformSizeConfigurations");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.GarmentCategory).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SizeCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SizeLabel).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Remarks).HasMaxLength(300);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.GarmentCategory, e.SizeCode })
            .IsUnique()
            .HasDatabaseName("IX_UniformSizeConfigurations_Company_Cat_Size");
    }
}

internal sealed class UnitDocumentAttachmentRecordConfiguration : IEntityTypeConfiguration<UnitDocumentAttachmentRecord>
{
    public void Configure(EntityTypeBuilder<UnitDocumentAttachmentRecord> entity)
    {
        entity.ToTable("UnitDocumentAttachments", "Fleet");
        entity.HasKey(e => e.Id).HasName("PK_UnitDocumentAttachments");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne<Unit>().WithMany().HasForeignKey(e => e.UnitId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.DocumentCategory).HasMaxLength(40).IsRequired();
        entity.Property(e => e.FileName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.FileExtension).HasMaxLength(20);
        entity.Property(e => e.FileUrl).HasMaxLength(400);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UnitId, e.DocumentCategory })
            .HasDatabaseName("IX_UnitDocumentAttachments_Company_Unit_Category");
    }
}
