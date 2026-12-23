using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class EmployeeMedicalHistoryTypeCatalogItemConfiguration : IEntityTypeConfiguration<EmployeeMedicalHistoryTypeCatalogItem>
{
    public void Configure(EntityTypeBuilder<EmployeeMedicalHistoryTypeCatalogItem> entity)
    {
        entity.ToTable("EmployeeMedicalHistoryTypes", "OccupationalHealth");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.Name });
        entity.HasMany(e => e.SubTypes)
            .WithOne(s => s.MedicalHistoryType)
            .HasForeignKey(s => s.MedicalHistoryTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class EmployeeMedicalHistorySubTypeCatalogItemConfiguration : IEntityTypeConfiguration<EmployeeMedicalHistorySubTypeCatalogItem>
{
    public void Configure(EntityTypeBuilder<EmployeeMedicalHistorySubTypeCatalogItem> entity)
    {
        entity.ToTable("EmployeeMedicalHistorySubTypes", "OccupationalHealth");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.MedicalHistoryTypeId, e.Name });
    }
}

internal sealed class TeleworkHomeOfficeLegacyExtensionConfiguration : IEntityTypeConfiguration<TeleworkHomeOfficeLegacyExtension>
{
    public void Configure(EntityTypeBuilder<TeleworkHomeOfficeLegacyExtension> entity)
    {
        entity.ToTable("TeleworkHomeOfficeLegacyExtensions", "WorkforceAttendance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PositionTitle).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Activities).HasMaxLength(1000).IsRequired();
        entity.Property(e => e.ContactPhone).HasMaxLength(40).IsRequired();
        entity.Property(e => e.ContactEmail).HasMaxLength(150).IsRequired();
        entity.Property(e => e.ComputerAssetTag).HasMaxLength(100).IsRequired();
        entity.Property(e => e.AuthorizerEmails).HasMaxLength(500).IsRequired();
        entity.Property(e => e.AuthorizerCopyEmails).HasMaxLength(500).IsRequired();
        entity.Property(e => e.NotificationMessage).HasMaxLength(1000).IsRequired();
        entity.HasOne(e => e.TeleworkHomeOfficeRecord)
            .WithMany()
            .HasForeignKey(e => e.TeleworkHomeOfficeRecordId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => e.TeleworkHomeOfficeRecordId).IsUnique();
        entity.HasIndex(e => e.CompanyId);
    }
}

internal sealed class OvertimeWorkLegacyExtensionConfiguration : IEntityTypeConfiguration<OvertimeWorkLegacyExtension>
{
    public void Configure(EntityTypeBuilder<OvertimeWorkLegacyExtension> entity)
    {
        entity.ToTable("OvertimeWorkLegacyExtensions", "WorkforceAttendance");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.PositionTitle).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AbsenceTypeCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AuthorizerEmails).HasMaxLength(500).IsRequired();
        entity.Property(e => e.AuthorizerCopyEmails).HasMaxLength(500).IsRequired();
        entity.Property(e => e.NotificationMessage).HasMaxLength(1000).IsRequired();
        entity.HasOne(e => e.OvertimeWorkRecord)
            .WithMany()
            .HasForeignKey(e => e.OvertimeWorkRecordId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => e.OvertimeWorkRecordId).IsUnique();
        entity.HasIndex(e => e.CompanyId);
    }
}

internal sealed class TaxCatalogLegacyRecordConfiguration : IEntityTypeConfiguration<TaxCatalogLegacyRecord>
{
    public void Configure(EntityTypeBuilder<TaxCatalogLegacyRecord> entity)
    {
        entity.ToTable("TaxCatalogLegacyRecords", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.TaxKey).HasMaxLength(60).IsRequired();
        entity.Property(e => e.LongName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.FactorType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.SatTaxCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.Percentage).HasPrecision(18, 6);
        entity.Property(e => e.RateOrFee).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ScopeName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PassiveAccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.PaymentAccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ActiveAccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CollectionAccountNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.SatTaxCode, e.TaxKey });
    }
}
