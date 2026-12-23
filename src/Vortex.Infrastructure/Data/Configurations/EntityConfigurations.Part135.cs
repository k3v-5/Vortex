using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class SecurityProfilePasswordPolicyConfiguration : IEntityTypeConfiguration<SecurityProfilePasswordPolicy>
{
    public void Configure(EntityTypeBuilder<SecurityProfilePasswordPolicy> entity)
    {
        entity.ToTable("SecurityProfilePasswordPolicies", "Administration");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne(e => e.SecurityProfileRole)
            .WithMany()
            .HasForeignKey(e => e.SecurityProfileRoleId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.SecurityProfileRoleId })
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");
    }
}

internal sealed class SecurityProfileModulePermissionConfiguration : IEntityTypeConfiguration<SecurityProfileModulePermission>
{
    public void Configure(EntityTypeBuilder<SecurityProfileModulePermission> entity)
    {
        entity.ToTable("SecurityProfileModulePermissions", "Administration");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ModuleName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne(e => e.SecurityProfileRole)
            .WithMany()
            .HasForeignKey(e => e.SecurityProfileRoleId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.SecurityProfileRoleId, e.ModuleNodeId });
    }
}

internal sealed class AccountingPeriodLegacyControlConfiguration : IEntityTypeConfiguration<AccountingPeriodLegacyControl>
{
    public void Configure(EntityTypeBuilder<AccountingPeriodLegacyControl> entity)
    {
        entity.ToTable("AccountingPeriodLegacyControls", "Accounting");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RecalculatedBy).HasMaxLength(100);
        entity.Property(e => e.OpenedBy).HasMaxLength(100);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasOne(e => e.AccountingPeriod)
            .WithMany()
            .HasForeignKey(e => e.AccountingPeriodId)
            .OnDelete(DeleteBehavior.Cascade);
        entity.HasIndex(e => new { e.CompanyId, e.AccountingPeriodId })
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");
    }
}
