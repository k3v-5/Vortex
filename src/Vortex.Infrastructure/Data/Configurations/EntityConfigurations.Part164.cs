using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class UserPasswordHistoryLogConfiguration : IEntityTypeConfiguration<UserPasswordHistoryLog>
{
    public void Configure(EntityTypeBuilder<UserPasswordHistoryLog> entity)
    {
        entity.ToTable("UserPasswordHistoryLogs", "CorporateSecurity");
        entity.HasKey(e => e.Id).HasName("PK_UserPasswordHistoryLogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.Username).HasMaxLength(100).IsRequired();
        entity.Property(e => e.PasswordHash).HasMaxLength(500).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserId, e.CreatedAtUtc })
            .HasDatabaseName("IX_UserPasswordHistoryLogs_Company_User_Created");
    }
}

internal sealed class UserAlertConfigurationRecordConfiguration : IEntityTypeConfiguration<UserAlertConfigurationRecord>
{
    public void Configure(EntityTypeBuilder<UserAlertConfigurationRecord> entity)
    {
        entity.ToTable("UserAlertConfigurations", "CorporateSecurity");
        entity.HasKey(e => e.Id).HasName("PK_UserAlertConfigurations");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.AlertCode).HasMaxLength(50).IsRequired();
        entity.Property(e => e.AlertName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserId, e.AlertId }).IsUnique()
            .HasDatabaseName("IX_UserAlertConfigurations_Company_User_Alert");
    }
}

internal sealed class UserBusinessRuleOverrideRecordConfiguration : IEntityTypeConfiguration<UserBusinessRuleOverrideRecord>
{
    public void Configure(EntityTypeBuilder<UserBusinessRuleOverrideRecord> entity)
    {
        entity.ToTable("UserBusinessRuleOverrides", "CorporateSecurity");
        entity.HasKey(e => e.Id).HasName("PK_UserBusinessRuleOverrides");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.RuleCode).HasMaxLength(80).IsRequired();
        entity.Property(e => e.RuleDescription).HasMaxLength(250).IsRequired();
        entity.Property(e => e.MenuOption).HasMaxLength(120);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserId, e.RuleId }).IsUnique()
            .HasDatabaseName("IX_UserBusinessRuleOverrides_Company_User_Rule");
    }
}

internal sealed class UserNotificationChannelRecordConfiguration : IEntityTypeConfiguration<UserNotificationChannelRecord>
{
    public void Configure(EntityTypeBuilder<UserNotificationChannelRecord> entity)
    {
        entity.ToTable("UserNotificationChannels", "CorporateSecurity");
        entity.HasKey(e => e.Id).HasName("PK_UserNotificationChannels");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.ChannelMedium).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(200).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserId, e.NotificationId }).IsUnique()
            .HasDatabaseName("IX_UserNotificationChannels_Company_User_Notification");
    }
}

internal sealed class UserAutoReportSubscriptionRecordConfiguration : IEntityTypeConfiguration<UserAutoReportSubscriptionRecord>
{
    public void Configure(EntityTypeBuilder<UserAutoReportSubscriptionRecord> entity)
    {
        entity.ToTable("UserAutoReportSubscriptions", "CorporateSecurity");
        entity.HasKey(e => e.Id).HasName("PK_UserAutoReportSubscriptions");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.ReportName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.RecipientTo).HasMaxLength(250);
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.UserId, e.AutoReportId })
            .HasDatabaseName("IX_UserAutoReportSubscriptions_Company_User_Report");
    }
}

internal sealed class DistributorPortalCredentialConfiguration : IEntityTypeConfiguration<DistributorPortalCredential>
{
    public void Configure(EntityTypeBuilder<DistributorPortalCredential> entity)
    {
        entity.ToTable("DistributorPortalCredentials", "Distribution");
        entity.HasKey(e => e.Id).HasName("PK_DistributorPortalCredentials");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.Distributor).WithMany().HasForeignKey(e => e.DistributorId).OnDelete(DeleteBehavior.Cascade);
        entity.Property(e => e.DistributorCode).HasMaxLength(40);
        entity.Property(e => e.DistributorName).HasMaxLength(150);
        entity.Property(e => e.PortalUsername).HasMaxLength(60).IsRequired();
        entity.Property(e => e.PasswordHash).HasMaxLength(500).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.DistributorId }).IsUnique()
            .HasDatabaseName("IX_DistributorPortalCredentials_Company_Distributor");
        entity.HasIndex(e => new { e.CompanyId, e.PortalUsername })
            .HasDatabaseName("IX_DistributorPortalCredentials_Company_Username");
    }
}

internal sealed class VacationFiscalPeriodCatalogConfiguration : IEntityTypeConfiguration<VacationFiscalPeriodCatalog>
{
    public void Configure(EntityTypeBuilder<VacationFiscalPeriodCatalog> entity)
    {
        entity.ToTable("VacationFiscalPeriodCatalogs", "EmployeeVacations");
        entity.HasKey(e => e.Id).HasName("PK_VacationFiscalPeriodCatalogs");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.PeriodLabel).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.StartYear, e.EndYear }).IsUnique()
            .HasDatabaseName("IX_VacationFiscalPeriodCatalogs_Company_Years");
    }
}

internal sealed class EmployeeVacationPeriodBalanceConfiguration : IEntityTypeConfiguration<EmployeeVacationPeriodBalance>
{
    public void Configure(EntityTypeBuilder<EmployeeVacationPeriodBalance> entity)
    {
        entity.ToTable("EmployeeVacationPeriodBalances", "EmployeeVacations");
        entity.HasKey(e => e.Id).HasName("PK_EmployeeVacationPeriodBalances");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.Employee).WithMany().HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.VacationPeriod).WithMany().HasForeignKey(e => e.VacationPeriodId).OnDelete(DeleteBehavior.Restrict);
        entity.Property(e => e.VacationBonusAmount).HasPrecision(18, 2);
        entity.Property(e => e.RemainingBalanceDays).HasPrecision(10, 2);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.VacationPeriodId }).IsUnique()
            .HasDatabaseName("IX_EmployeeVacationPeriodBalances_Company_Emp_Period");
    }
}

internal sealed class EmployeeVacationDayDetailConfiguration : IEntityTypeConfiguration<EmployeeVacationDayDetail>
{
    public void Configure(EntityTypeBuilder<EmployeeVacationDayDetail> entity)
    {
        entity.ToTable("EmployeeVacationDayDetails", "EmployeeVacations");
        entity.HasKey(e => e.Id).HasName("PK_EmployeeVacationDayDetails");
        entity.HasOne<Company>().WithMany().HasForeignKey(e => e.CompanyId).OnDelete(DeleteBehavior.Restrict);
        entity.HasOne(e => e.VacationRequest).WithMany().HasForeignKey(e => e.VacationRequestId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.Employee).WithMany().HasForeignKey(e => e.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(e => e.VacationPeriod).WithMany().HasForeignKey(e => e.VacationPeriodId).OnDelete(DeleteBehavior.SetNull);
        entity.Property(e => e.PaidBy).HasMaxLength(100);
        entity.Property(e => e.ChiefDeauthorizedBy).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CreatedBy).HasMaxLength(100).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.VacationDateUtc })
            .HasDatabaseName("IX_EmployeeVacationDayDetails_Company_Employee_Date");
    }
}
