using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> entity)
    {
        entity.ToTable("OutboxMessages", "Messaging");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.MessageType).HasMaxLength(256).IsRequired();
        entity.Property(e => e.DestinationQueue).HasMaxLength(128).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(32).IsRequired();
        entity.HasIndex(e => new { e.Status, e.ScheduledAtUtc })
        .HasDatabaseName("IX_Messaging_OutboxMessages_Status_ScheduledAtUtc");
    }
}

internal sealed class StatusCatalogEntryConfiguration : IEntityTypeConfiguration<StatusCatalogEntry>
{
    public void Configure(EntityTypeBuilder<StatusCatalogEntry> entity)
    {
        entity.ToTable("StatusCatalog", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CompanyId).IsRequired();
        entity.Property(e => e.Code).HasMaxLength(20).IsRequired();
        entity.Property(e => e.EntityType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.DisplayName).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.Code }).HasDatabaseName("IX_StatusCatalog_CompanyId_Code");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TenantBusinessRuleConfiguration : IEntityTypeConfiguration<TenantBusinessRule>
{
    public void Configure(EntityTypeBuilder<TenantBusinessRule> entity)
    {
        entity.ToTable("TenantBusinessRules", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CompanyId).IsRequired();
        entity.Property(e => e.RuleKey).HasMaxLength(100).IsRequired();
        entity.Property(e => e.RuleValue).HasMaxLength(500);
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        entity.Property(e => e.DeletedBy).HasMaxLength(100);
        entity.HasIndex(e => new { e.CompanyId, e.RuleKey }).HasDatabaseName("IX_TenantBusinessRules_CompanyId_RuleKey");
    }
}

internal sealed class CanonicalGpsPositionConfiguration : IEntityTypeConfiguration<CanonicalGpsPosition>
{
    public void Configure(EntityTypeBuilder<CanonicalGpsPosition> entity)
    {
        entity.ToTable("GpsPositions", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CompanyId).IsRequired();
    }
}

internal sealed class CanonicalDeviceModemConfiguration : IEntityTypeConfiguration<CanonicalDeviceModem>
{
    public void Configure(EntityTypeBuilder<CanonicalDeviceModem> entity)
    {
        entity.ToTable("DeviceModems", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CompanyId).IsRequired();
    }
}

internal sealed class CanonicalGpsDeviceConfiguration : IEntityTypeConfiguration<CanonicalGpsDevice>
{
    public void Configure(EntityTypeBuilder<CanonicalGpsDevice> entity)
    {
        entity.ToTable("GpsDevices", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CompanyId).IsRequired();
    }
}

internal sealed class CanonicalDeviceCommandConfiguration : IEntityTypeConfiguration<CanonicalDeviceCommand>
{
    public void Configure(EntityTypeBuilder<CanonicalDeviceCommand> entity)
    {
        entity.ToTable("DeviceCommands", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CompanyId).IsRequired();
    }
}

internal sealed class CanonicalMobileAssetConfiguration : IEntityTypeConfiguration<CanonicalMobileAsset>
{
    public void Configure(EntityTypeBuilder<CanonicalMobileAsset> entity)
    {
        entity.ToTable("MobileAssets", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CompanyId).IsRequired();
    }
}

internal sealed class CanonicalWsClientConfiguration : IEntityTypeConfiguration<CanonicalWsClient>
{
    public void Configure(EntityTypeBuilder<CanonicalWsClient> entity)
    {
        entity.ToTable("WsClients", "Commercial");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CompanyId).IsRequired();
    }
}

internal sealed class CanonicalJournalEntryConfiguration : IEntityTypeConfiguration<CanonicalJournalEntry>
{
    public void Configure(EntityTypeBuilder<CanonicalJournalEntry> entity)
    {
        entity.ToTable("JournalEntries", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CompanyId).IsRequired();
    }
}

internal sealed class CanonicalJournalEntryLineConfiguration : IEntityTypeConfiguration<CanonicalJournalEntryLine>
{
    public void Configure(EntityTypeBuilder<CanonicalJournalEntryLine> entity)
    {
        entity.ToTable("JournalEntryLines", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CompanyId).IsRequired();
    }
}

internal sealed class CanonicalGeneralLedgerAccountConfiguration : IEntityTypeConfiguration<CanonicalGeneralLedgerAccount>
{
    public void Configure(EntityTypeBuilder<CanonicalGeneralLedgerAccount> entity)
    {
        entity.ToTable("GeneralLedgerAccounts", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CompanyId).IsRequired();
    }
}

internal sealed class CanonicalExchangeRateConfiguration : IEntityTypeConfiguration<CanonicalExchangeRate>
{
    public void Configure(EntityTypeBuilder<CanonicalExchangeRate> entity)
    {
        entity.ToTable("ExchangeRates", "Treasury");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CompanyId).IsRequired();
    }
}

internal sealed class CanonicalInternalTicketConfiguration : IEntityTypeConfiguration<CanonicalInternalTicket>
{
    public void Configure(EntityTypeBuilder<CanonicalInternalTicket> entity)
    {
        entity.ToTable("InternalTickets", "Executive");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CompanyId).IsRequired();
    }
}

internal sealed class CanonicalTicketPriorityConfiguration : IEntityTypeConfiguration<CanonicalTicketPriority>
{
    public void Configure(EntityTypeBuilder<CanonicalTicketPriority> entity)
    {
        entity.ToTable("TicketPriorities", "Executive");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CompanyId).IsRequired();
    }
}

internal sealed class CanonicalTicketProjectConfiguration : IEntityTypeConfiguration<CanonicalTicketProject>
{
    public void Configure(EntityTypeBuilder<CanonicalTicketProject> entity)
    {
        entity.ToTable("TicketProjects", "Executive");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.CompanyId).IsRequired();
    }
}

internal sealed class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> entity)
    {
        entity.ToTable("Companies", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.BusinessName).HasMaxLength(200).IsRequired();
        entity.Property(e => e.TradeName).HasMaxLength(150);
        entity.Property(e => e.Rfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.CompanyCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.IsDemo).HasDefaultValue(false);
        entity.Property(e => e.EnvironmentType).HasMaxLength(20).HasDefaultValue("Production").IsRequired();

        entity.HasOne(e => e.TaxProfile)
        .WithOne()
        .HasForeignKey<CompanyTaxProfile>(e => e.CompanyId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.DigitalCertificate)
        .WithOne()
        .HasForeignKey<CompanyDigitalCertificate>(e => e.CompanyId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.BillingConfig)
        .WithOne()
        .HasForeignKey<CompanyBillingConfig>(e => e.CompanyId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class MenuNavigationNodeConfiguration : IEntityTypeConfiguration<MenuNavigationNode>
{
    public void Configure(EntityTypeBuilder<MenuNavigationNode> entity)
    {
        entity.ToTable("MenuNavigationNodes", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(100).IsRequired();
        entity.Property(e => e.TitleEn).HasMaxLength(150).IsRequired();
        entity.Property(e => e.TitleEs).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Icon).HasMaxLength(50).IsRequired();
        entity.Property(e => e.CanonicalScreenKey).HasMaxLength(100);
        entity.Property(e => e.ScreenKey).HasMaxLength(150);
        entity.Property(e => e.RoutePath).HasMaxLength(150);
        entity.Property(e => e.RequiredPermission).HasMaxLength(100);
        entity.Property(e => e.Domain).HasMaxLength(50).IsRequired();

        entity.HasIndex(e => e.CanonicalScreenKey);
        entity.HasIndex(e => e.ScreenKey);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SystemUserConfiguration : IEntityTypeConfiguration<SystemUser>
{
    public void Configure(EntityTypeBuilder<SystemUser> entity)
    {
        entity.ToTable("SystemUsers", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Username).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Email).HasMaxLength(100).IsRequired();
        entity.Property(e => e.FullName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.PasswordHash).HasMaxLength(255).IsRequired();
        entity.Property(e => e.FailedLoginCount).IsRequired().HasDefaultValue(0);
        entity.Property(e => e.LockoutEndUtc);
        entity.Property(e => e.LastLoginAtUtc);

        entity.HasIndex(e => e.Username);
        entity.HasIndex(e => e.Email);
        entity.HasIndex(e => new { e.Username, e.IsDeleted }).HasDatabaseName("IX_SystemUsers_Username_IsDeleted");
        entity.HasIndex(e => e.DefaultCompanyId).HasDatabaseName("IX_SystemUsers_DefaultCompanyId");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SecurityRoleConfiguration : IEntityTypeConfiguration<SecurityRole>
{
    public void Configure(EntityTypeBuilder<SecurityRole> entity)
    {
        entity.ToTable("SecurityRoles", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(50).IsRequired();
        entity.Property(e => e.NameEn).HasMaxLength(100).IsRequired();
        entity.Property(e => e.NameEs).HasMaxLength(100).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(250);
        entity.HasIndex(e => e.Code);
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class UserCompanyAccessConfiguration : IEntityTypeConfiguration<UserCompanyAccess>
{
    public void Configure(EntityTypeBuilder<UserCompanyAccess> entity)
    {
        entity.ToTable("UserCompanyAccesses", "Master");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.UserId, e.CompanyId }).HasDatabaseName("IX_UserCompanyAccesses_UserId_CompanyId");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class UserRoleAssignmentConfiguration : IEntityTypeConfiguration<UserRoleAssignment>
{
    public void Configure(EntityTypeBuilder<UserRoleAssignment> entity)
    {
        entity.ToTable("UserRoleAssignments", "Master");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.UserId, e.RoleId });
        entity.HasIndex(e => e.CompanyId);
        entity.HasIndex(e => new { e.UserId, e.RoleId, e.CompanyId }).HasDatabaseName("IX_UserRoleAssignments_UserId_RoleId_CompanyId");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class RoleMenuPermissionConfiguration : IEntityTypeConfiguration<RoleMenuPermission>
{
    public void Configure(EntityTypeBuilder<RoleMenuPermission> entity)
    {
        entity.ToTable("RoleMenuPermissions", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RoleId).IsRequired();
        entity.Property(e => e.MenuNodeId).IsRequired();
        entity.Property(e => e.CompanyId);
        entity.Property(e => e.CanView).IsRequired().HasDefaultValue(true);
        entity.Property(e => e.CanCreate).IsRequired().HasDefaultValue(false);
        entity.Property(e => e.CanUpdate).IsRequired().HasDefaultValue(false);
        entity.Property(e => e.CanDelete).IsRequired().HasDefaultValue(false);
        entity.Property(e => e.CanExport).IsRequired().HasDefaultValue(false);
        entity.Property(e => e.CanExecute).IsRequired().HasDefaultValue(false);

        entity.HasIndex(e => new { e.RoleId, e.CompanyId });
        entity.HasIndex(e => e.MenuNodeId);
        entity.HasIndex(e => new { e.RoleId, e.MenuNodeId, e.CompanyId }).HasDatabaseName("IX_RoleMenuPermissions_RoleId_MenuNodeId_CompanyId");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
