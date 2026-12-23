using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class CompanyOperationalParameterProfileConfiguration : IEntityTypeConfiguration<CompanyOperationalParameterProfile>
{
    public void Configure(EntityTypeBuilder<CompanyOperationalParameterProfile> entity)
    {
        entity.ToTable("CompanyOperationalParameterProfiles", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.LegalRepresentative).HasMaxLength(150);
        entity.Property(e => e.WebsiteUrl).HasMaxLength(250);
        entity.Property(e => e.BackupEmail).HasMaxLength(250);
        entity.Property(e => e.Slogan).HasMaxLength(300);
        entity.Property(e => e.SettlementPolicyNote).HasMaxLength(500);
        entity.Property(e => e.NotificationContact1).HasMaxLength(150);
        entity.Property(e => e.NotificationContact2).HasMaxLength(150);
        entity.Property(e => e.NotificationContact3).HasMaxLength(150);
        entity.Property(e => e.TaxPercentage).HasPrecision(18, 4);
        entity.Property(e => e.SettlementLogoPath).HasMaxLength(300);
        entity.Property(e => e.InternalAccountCode).HasMaxLength(60);
        entity.Property(e => e.InvoiceLogoPath).HasMaxLength(300);
        entity.Property(e => e.InvoiceLogo2Path).HasMaxLength(300);
        entity.Property(e => e.InvoiceLogo3Path).HasMaxLength(300);
        entity.Property(e => e.DefaultCurrency).HasMaxLength(10);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => e.CompanyId)
            .IsUnique()
            .HasDatabaseName("IX_CompanyOperationalParameterProfiles_CompanyId");
        entity.HasOne<Company>()
            .WithOne()
            .HasForeignKey<CompanyOperationalParameterProfile>(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class CompanyDepartmentContactRecordConfiguration : IEntityTypeConfiguration<CompanyDepartmentContactRecord>
{
    public void Configure(EntityTypeBuilder<CompanyDepartmentContactRecord> entity)
    {
        entity.ToTable("CompanyDepartmentContactRecords", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ContactRole).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ContactName).HasMaxLength(150);
        entity.Property(e => e.Email1).HasMaxLength(150);
        entity.Property(e => e.Email2).HasMaxLength(150);
        entity.Property(e => e.Phone1).HasMaxLength(50);
        entity.Property(e => e.Phone2).HasMaxLength(50);
        entity.Property(e => e.Nextel).HasMaxLength(50);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.ContactRole })
            .IsUnique()
            .HasDatabaseName("IX_CompanyDepartmentContactRecords_CompanyId_ContactRole");
        entity.HasOne<Company>()
            .WithMany()
            .HasForeignKey(e => e.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
