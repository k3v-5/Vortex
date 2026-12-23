using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class SystemModuleCatalogLegacyRecordConfiguration : IEntityTypeConfiguration<SystemModuleCatalogLegacyRecord>
{
    public void Configure(EntityTypeBuilder<SystemModuleCatalogLegacyRecord> entity)
    {
        entity.ToTable("SystemModuleCatalogLegacyRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_SystemModuleCatalogLegacyRecords");
        entity.Property(e => e.MainModule).HasMaxLength(80).IsRequired();
        entity.Property(e => e.SubModule).HasMaxLength(80).IsRequired();
        entity.Property(e => e.OptionName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.ComponentName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.AspxPath).HasMaxLength(160).IsRequired();
        entity.Property(e => e.WeightScore).HasPrecision(18, 4);
        entity.Property(e => e.AssignedRolesSummary).HasMaxLength(200);
        entity.HasIndex(e => new { e.CompanyId, e.MainModule, e.SubModule })
            .HasDatabaseName("IX_SystemModuleCatalogLegacyRecords_CompanyMainSub");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SatArt69BBlacklistEntryRecordConfiguration : IEntityTypeConfiguration<SatArt69BBlacklistEntryRecord>
{
    public void Configure(EntityTypeBuilder<SatArt69BBlacklistEntryRecord> entity)
    {
        entity.ToTable("SatArt69BBlacklistEntryRecords", "Executive");
        entity.HasKey(e => e.Id).HasName("PK_SatArt69BBlacklistEntryRecords");
        entity.Property(e => e.TaxpayerRfc).HasMaxLength(20).IsRequired();
        entity.Property(e => e.TaxpayerName).HasMaxLength(220).IsRequired();
        entity.Property(e => e.SatSituation).HasMaxLength(40).IsRequired();
        entity.Property(e => e.PresumptionOfficialGazette).HasMaxLength(80);
        entity.Property(e => e.DefinitiveOfficialGazette).HasMaxLength(80);
        entity.Property(e => e.Notes).HasMaxLength(300);
        entity.HasIndex(e => new { e.CompanyId, e.TaxpayerRfc, e.SatSituation })
            .HasDatabaseName("IX_SatArt69BBlacklistEntryRecords_CompanyRfcSit");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TireTreadInventoryLegacyRecordConfiguration : IEntityTypeConfiguration<TireTreadInventoryLegacyRecord>
{
    public void Configure(EntityTypeBuilder<TireTreadInventoryLegacyRecord> entity)
    {
        entity.ToTable("TireTreadInventoryLegacyRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_TireTreadInventoryLegacyRecords");
        entity.Property(e => e.TireCode).HasMaxLength(40).IsRequired();
        entity.Property(e => e.SerialNumber).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Brand).HasMaxLength(60).IsRequired();
        entity.Property(e => e.Model).HasMaxLength(80).IsRequired();
        entity.Property(e => e.Size).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TireType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.CurrentUnitNumber).HasMaxLength(40);
        entity.Property(e => e.AxlePosition).HasMaxLength(40);
        entity.Property(e => e.CurrentTreadDepthMm).HasPrecision(18, 4);
        entity.Property(e => e.MinimumAllowedMm).HasPrecision(18, 4);
        entity.Property(e => e.ConditionStatus).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.ConditionStatus, e.TireCode })
            .HasDatabaseName("IX_TireTreadInventoryLegacyRecords_CompanyStatusCode");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class BiometricAttendancePunchLegacyRecordConfiguration : IEntityTypeConfiguration<BiometricAttendancePunchLegacyRecord>
{
    public void Configure(EntityTypeBuilder<BiometricAttendancePunchLegacyRecord> entity)
    {
        entity.ToTable("BiometricAttendancePunchLegacyRecords", "Payroll");
        entity.HasKey(e => e.Id).HasName("PK_BiometricAttendancePunchLegacyRecords");
        entity.Property(e => e.DeviceName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.EmployeeNumber).HasMaxLength(30).IsRequired();
        entity.Property(e => e.EmployeeFullName).HasMaxLength(160).IsRequired();
        entity.Property(e => e.CheckType).HasMaxLength(30).IsRequired();
        entity.Property(e => e.VerificationMethod).HasMaxLength(30).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.DeviceId, e.CheckTimestampUtc })
            .HasDatabaseName("IX_BiometricAttendancePunchLegacyRecords_CompanyDeviceTime");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SystemPageAccessAuditLegacyRecordConfiguration : IEntityTypeConfiguration<SystemPageAccessAuditLegacyRecord>
{
    public void Configure(EntityTypeBuilder<SystemPageAccessAuditLegacyRecord> entity)
    {
        entity.ToTable("SystemPageAccessAuditLegacyRecords", "Master");
        entity.HasKey(e => e.Id).HasName("PK_SystemPageAccessAuditLegacyRecords");
        entity.Property(e => e.ScreenAspxName).HasMaxLength(140).IsRequired();
        entity.Property(e => e.MenuOptionName).HasMaxLength(140).IsRequired();
        entity.Property(e => e.Username).HasMaxLength(80).IsRequired();
        entity.Property(e => e.UserIpAddress).HasMaxLength(60).IsRequired();
        entity.HasIndex(e => new { e.CompanyId, e.AccessReportType, e.AccessTimestampUtc })
            .HasDatabaseName("IX_SystemPageAccessAuditLegacyRecords_CompanyTypeTime");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class TrailerMaintenanceOrderBrowserRecordConfiguration : IEntityTypeConfiguration<TrailerMaintenanceOrderBrowserRecord>
{
    public void Configure(EntityTypeBuilder<TrailerMaintenanceOrderBrowserRecord> entity)
    {
        entity.ToTable("TrailerMaintenanceOrderBrowserRecords", "Workshop");
        entity.HasKey(e => e.Id).HasName("PK_TrailerMaintenanceOrderBrowserRecords");
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TrailerNumber).HasMaxLength(40).IsRequired();
        entity.Property(e => e.TrailerType).HasMaxLength(60).IsRequired();
        entity.Property(e => e.MaintenanceType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Priority).HasMaxLength(30).IsRequired();
        entity.Property(e => e.WorkshopName).HasMaxLength(120).IsRequired();
        entity.Property(e => e.MechanicName).HasMaxLength(140);
        entity.Property(e => e.Status).HasMaxLength(30).IsRequired();
        entity.Property(e => e.TotalCost).HasPrecision(18, 4);
        entity.HasIndex(e => new { e.CompanyId, e.TrailerNumber, e.Status })
            .HasDatabaseName("IX_TrailerMaintenanceOrderBrowserRecords_CompanyTrailerStatus");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}
