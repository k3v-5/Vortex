using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class TenantCopilotQuotaConfiguration : IEntityTypeConfiguration<TenantCopilotQuota>
{
    public void Configure(EntityTypeBuilder<TenantCopilotQuota> entity)
    {
        entity.ToTable("TenantCopilotQuotas", "Control");
        entity.HasKey(e => e.Id).HasName("PK_TenantCopilotQuotas");
        entity.Property(e => e.PeriodYearMonth).HasMaxLength(10).IsRequired();
        entity.Property(e => e.LastRequestDayUtc).HasMaxLength(12).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(120).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(120);
        entity.Property(e => e.DeletedBy).HasMaxLength(120);
        entity.HasIndex(e => e.CompanyId)
            .IsUnique()
            .HasDatabaseName("IX_TenantCopilotQuotas_CompanyId");
    }
}

internal sealed class McpToolInvocationAuditConfiguration : IEntityTypeConfiguration<McpToolInvocationAudit>
{
    public void Configure(EntityTypeBuilder<McpToolInvocationAudit> entity)
    {
        entity.ToTable("McpToolInvocationAudits", "Control");
        entity.HasKey(e => e.Id).HasName("PK_McpToolInvocationAudits");
        entity.Property(e => e.Username).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ToolName).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ScreenKey).HasMaxLength(120);
        entity.Property(e => e.CallerSensitivityLevel).HasMaxLength(20).IsRequired();
        entity.Property(e => e.ErrorCode).HasMaxLength(60);
        entity.Property(e => e.CreatedBy).HasMaxLength(120).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(120);
        entity.Property(e => e.DeletedBy).HasMaxLength(120);
        entity.HasIndex(e => new { e.CompanyId, e.InvokedAtUtc })
            .HasDatabaseName("IX_McpToolInvocationAudits_Comp_Date");
    }
}
