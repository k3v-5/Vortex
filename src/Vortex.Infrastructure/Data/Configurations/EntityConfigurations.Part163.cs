using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class SatCfdiUseCatalogRecordConfiguration : IEntityTypeConfiguration<SatCfdiUseCatalogRecord>
{
    public void Configure(EntityTypeBuilder<SatCfdiUseCatalogRecord> entity)
    {
        entity.ToTable("SatCfdiUseCatalogRecords", "BillingCfdi");
        entity.HasKey(e => e.Id).HasName("PK_SatCfdiUseCatalogRecords");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.SatCode).HasMaxLength(20).IsRequired();
        entity.Property(e => e.SatDescription).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.SatCode }).IsUnique()
            .HasDatabaseName("IX_SatCfdiUseCatalogRecords_Company_SatCode");
    }
}

internal sealed class UserExpenseComplementLimitConfiguration : IEntityTypeConfiguration<UserExpenseComplementLimit>
{
    public void Configure(EntityTypeBuilder<UserExpenseComplementLimit> entity)
    {
        entity.ToTable("UserExpenseComplementLimits", "CorporateSecurity");
        entity.HasKey(e => e.Id).HasName("PK_UserExpenseComplementLimits");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.ExpenseConceptName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.AuthorizerUsername).HasMaxLength(100).IsRequired();
        entity.Property(e => e.MinAmount).HasPrecision(18, 2);
        entity.Property(e => e.MaxAmount).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserId, e.ExpenseConceptId, e.AuthorizerUsername })
            .HasDatabaseName("IX_UserExpenseComplementLimits_Company_User_Concept_Authorizer");
    }
}

internal sealed class UserLegacyAccountProfileConfiguration : IEntityTypeConfiguration<UserLegacyAccountProfile>
{
    public void Configure(EntityTypeBuilder<UserLegacyAccountProfile> entity)
    {
        entity.ToTable("UserLegacyAccountProfiles", "CorporateSecurity");
        entity.HasKey(e => e.Id).HasName("PK_UserLegacyAccountProfiles");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.ProfileRole).WithMany().HasForeignKey(e => e.ProfileRoleId).OnDelete(DeleteBehavior.SetNull);
        entity.Property(e => e.Username).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FullName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Email).HasMaxLength(200).IsRequired();
        entity.Property(e => e.ProfileName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.MinPurchaseAmount).HasPrecision(18, 2);
        entity.Property(e => e.MaxPurchaseAmount).HasPrecision(18, 2);
        entity.Property(e => e.MinPurchaseOrderAuth).HasPrecision(18, 2);
        entity.Property(e => e.MaxPurchaseOrderAuth).HasPrecision(18, 2);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserId }).IsUnique()
            .HasDatabaseName("IX_UserLegacyAccountProfiles_Company_User");
        entity.HasIndex(e => new { e.CompanyId, e.Username })
            .HasDatabaseName("IX_UserLegacyAccountProfiles_Company_Username");
    }
}

internal sealed class UserLegacySecurityExtensionConfiguration : IEntityTypeConfiguration<UserLegacySecurityExtension>
{
    public void Configure(EntityTypeBuilder<UserLegacySecurityExtension> entity)
    {
        entity.ToTable("UserLegacySecurityExtensions", "CorporateSecurity");
        entity.HasKey(e => e.Id).HasName("PK_UserLegacySecurityExtensions");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.PasswordHash).HasMaxLength(500).IsRequired();
        entity.Property(e => e.ExternalUserType).HasMaxLength(30);
        entity.Property(e => e.OptionsProfileName).HasMaxLength(80);
        entity.Property(e => e.Phone).HasMaxLength(30);
        entity.Property(e => e.Extension).HasMaxLength(20);
        entity.Property(e => e.MobilePhone).HasMaxLength(30);
        entity.Property(e => e.Observations).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserId }).IsUnique()
            .HasDatabaseName("IX_UserLegacySecurityExtensions_Company_User");
    }
}

internal sealed class UserLegacyDispatchAndFleetFlagsConfiguration : IEntityTypeConfiguration<UserLegacyDispatchAndFleetFlags>
{
    public void Configure(EntityTypeBuilder<UserLegacyDispatchAndFleetFlags> entity)
    {
        entity.ToTable("UserLegacyDispatchAndFleetFlags", "CorporateSecurity");
        entity.HasKey(e => e.Id).HasName("PK_UserLegacyDispatchAndFleetFlags");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserId }).IsUnique()
            .HasDatabaseName("IX_UserLegacyDispatchAndFleetFlags_Company_User");
    }
}

internal sealed class UserLegacyFinancePermissionFlagsConfiguration : IEntityTypeConfiguration<UserLegacyFinancePermissionFlags>
{
    public void Configure(EntityTypeBuilder<UserLegacyFinancePermissionFlags> entity)
    {
        entity.ToTable("UserLegacyFinancePermissionFlags", "CorporateSecurity");
        entity.HasKey(e => e.Id).HasName("PK_UserLegacyFinancePermissionFlags");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserId }).IsUnique()
            .HasDatabaseName("IX_UserLegacyFinancePermissionFlags_Company_User");
    }
}

internal sealed class UserLegacyBillingAndAutoReportFlagsConfiguration : IEntityTypeConfiguration<UserLegacyBillingAndAutoReportFlags>
{
    public void Configure(EntityTypeBuilder<UserLegacyBillingAndAutoReportFlags> entity)
    {
        entity.ToTable("UserLegacyBillingAndAutoReportFlags", "CorporateSecurity");
        entity.HasKey(e => e.Id).HasName("PK_UserLegacyBillingAndAutoReportFlags");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.AutoReportRecipientEmails).HasMaxLength(250);
        entity.Property(e => e.AutoReportCcEmails).HasMaxLength(250);
        entity.Property(e => e.AutoReportBccEmails).HasMaxLength(150);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserId }).IsUnique()
            .HasDatabaseName("IX_UserLegacyBillingAndAutoReportFlags_Company_User");
    }
}
