using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class UserPermissionOverrideConfiguration : IEntityTypeConfiguration<UserPermissionOverride>
{
    public void Configure(EntityTypeBuilder<UserPermissionOverride> entity)
    {
        entity.ToTable("UserPermissionOverrides", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UserId).IsRequired();
        entity.Property(e => e.CompanyId);
        entity.Property(e => e.MenuNodeId);
        entity.Property(e => e.Permission).HasMaxLength(50).IsRequired();
        entity.Property(e => e.IsGranted).IsRequired();

        entity.HasIndex(e => new { e.UserId, e.CompanyId });
        entity.HasIndex(e => e.MenuNodeId);
        entity.HasIndex(e => new { e.UserId, e.CompanyId, e.MenuNodeId }).HasDatabaseName("IX_UserPermissionOverrides_UserId_CompanyId_MenuNodeId");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class ApiRoutePermissionMapConfiguration : IEntityTypeConfiguration<ApiRoutePermissionMap>
{
    public void Configure(EntityTypeBuilder<ApiRoutePermissionMap> entity)
    {
        entity.ToTable("ApiRoutePermissionMaps", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.RoutePrefix).HasMaxLength(200).IsRequired();
        entity.Property(e => e.MenuNodeId).IsRequired();
        entity.Property(e => e.HttpMethod).HasMaxLength(10);
        entity.Property(e => e.RequiredPermission).HasMaxLength(50);
        entity.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);

        entity.HasIndex(e => e.RoutePrefix);
        entity.HasIndex(e => e.MenuNodeId);
        entity.HasIndex(e => new { e.RoutePrefix, e.IsActive }).HasDatabaseName("IX_ApiRoutePermissionMaps_RoutePrefix_IsActive");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class UserRefreshTokenConfiguration : IEntityTypeConfiguration<UserRefreshToken>
{
    public void Configure(EntityTypeBuilder<UserRefreshToken> entity)
    {
        entity.ToTable("UserRefreshTokens", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.UserId).IsRequired();
        entity.Property(e => e.Token).HasMaxLength(500).IsRequired();
        entity.Property(e => e.ExpiresAtUtc).IsRequired();
        entity.Property(e => e.IsRevoked).IsRequired().HasDefaultValue(false);
        entity.Property(e => e.CreatedByIp).HasMaxLength(100);
        entity.Property(e => e.RevokedByIp).HasMaxLength(100);
        entity.Property(e => e.ReplacedByToken).HasMaxLength(500);

        entity.HasIndex(e => e.Token).IsUnique();
        entity.HasIndex(e => e.UserId);
        entity.HasIndex(e => new { e.Token, e.IsRevoked }).HasDatabaseName("IX_UserRefreshTokens_Token_IsRevoked");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class SecurityAuditLogConfiguration : IEntityTypeConfiguration<SecurityAuditLog>
{
    public void Configure(EntityTypeBuilder<SecurityAuditLog> entity)
    {
        entity.ToTable("SecurityAuditLogs", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).ValueGeneratedOnAdd();
        entity.Property(e => e.UserId);
        entity.Property(e => e.Username).HasMaxLength(100);
        entity.Property(e => e.CompanyId);
        entity.Property(e => e.ScreenKey).HasMaxLength(150);
        entity.Property(e => e.Action).HasMaxLength(100).IsRequired();
        entity.Property(e => e.HttpMethod).HasMaxLength(10);
        entity.Property(e => e.Route).HasMaxLength(250);
        entity.Ignore(e => e.RoutePath);
        entity.Property(e => e.IpAddress).HasMaxLength(100);
        entity.Property(e => e.UserAgent).HasMaxLength(500);
        entity.Property(e => e.StatusCode).IsRequired();
        entity.Property(e => e.Details);
        entity.Property(e => e.TimestampUtc).IsRequired();

        entity.HasIndex(e => e.UserId);
        entity.HasIndex(e => e.CompanyId);
        entity.HasIndex(e => e.TimestampUtc);
        entity.HasIndex(e => e.Action);
        entity.HasIndex(e => new { e.CompanyId, e.TimestampUtc }).HasDatabaseName("IX_SecurityAuditLogs_CompanyId_TimestampUtc");
        entity.HasIndex(e => new { e.UserId, e.TimestampUtc }).HasDatabaseName("IX_SecurityAuditLogs_UserId_TimestampUtc");
        entity.HasQueryFilter(e => !e.IsDeleted);
    }
}

internal sealed class AreaTrabajoConfiguration : IEntityTypeConfiguration<AreaTrabajo>
{
    public void Configure(EntityTypeBuilder<AreaTrabajo> entity)
    {
        entity.ToTable("WorkAreas", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Nombre).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Estatus).HasMaxLength(50).IsRequired();
    }
}

internal sealed class UnitConfiguration : IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> entity)
    {
        entity.ToTable("Units", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EconomicNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Vin).HasMaxLength(17).IsRequired();
        entity.Property(e => e.Plate).HasMaxLength(20);
        entity.Property(e => e.Brand).HasMaxLength(50);
        entity.Property(e => e.UnitType).HasMaxLength(50);
        entity.Property(e => e.Status).HasMaxLength(50);


        entity.HasOne(e => e.Specification)
        .WithOne()
        .HasForeignKey<UnitSpecification>(e => e.UnitId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.Insurance)
        .WithOne()
        .HasForeignKey<UnitInsurance>(e => e.UnitId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.SctInspection)
        .WithOne()
        .HasForeignKey<UnitSctInspection>(e => e.UnitId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.Telemetry)
        .WithOne()
        .HasForeignKey<UnitTelemetry>(e => e.UnitId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> entity)
    {
        entity.ToTable("Employees", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EmployeeNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.FirstName).HasMaxLength(100);
        entity.Property(e => e.LastName).HasMaxLength(100);
        entity.Property(e => e.FullName).HasMaxLength(250).IsRequired();
        entity.Property(e => e.Rfc).HasMaxLength(13).IsRequired();
        entity.Property(e => e.Curp).HasMaxLength(18).IsRequired();
        entity.Property(e => e.JobTitle).HasMaxLength(100);
        entity.Property(e => e.Status).HasMaxLength(50);
        entity.Property(e => e.Email).HasMaxLength(150);
        entity.Property(e => e.Phone).HasMaxLength(50);

        entity.HasOne(e => e.Employment)
        .WithOne()
        .HasForeignKey<EmployeeEmployment>(em => em.EmployeeId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.SocialSecurity)
        .WithOne()
        .HasForeignKey<EmployeeSocialSecurity>(ss => ss.EmployeeId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.DriverProfile)
        .WithOne()
        .HasForeignKey<EmployeeDriverProfile>(dp => dp.EmployeeId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasMany(e => e.Incidents)
        .WithOne()
        .HasForeignKey(i => i.EmployeeId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class EmployeeEmploymentConfiguration : IEntityTypeConfiguration<EmployeeEmployment>
{
    public void Configure(EntityTypeBuilder<EmployeeEmployment> entity)
    {
        entity.ToTable("EmployeeEmployments", "Payroll");
        entity.HasKey(e => e.EmployeeId);
        entity.Property(e => e.Department).HasMaxLength(100);
        entity.Property(e => e.Position).HasMaxLength(100);
        entity.Property(e => e.BankName).HasMaxLength(100);
        entity.Property(e => e.BankAccount).HasMaxLength(50);
        entity.Property(e => e.Clabe).HasMaxLength(20);
        entity.Property(e => e.DailySalary).HasColumnType("decimal(18,2)");
        entity.Property(e => e.MonthlySalary).HasColumnType("decimal(18,2)");
        entity.Property(e => e.WeeklySalary).HasColumnType("decimal(18,2)");
        entity.Property(e => e.PayPerKilometerRate).HasColumnType("decimal(18,2)");
    }
}

internal sealed class EmployeeSocialSecurityConfiguration : IEntityTypeConfiguration<EmployeeSocialSecurity>
{
    public void Configure(EntityTypeBuilder<EmployeeSocialSecurity> entity)
    {
        entity.ToTable("EmployeeSocialSecurities", "Payroll");
        entity.HasKey(e => e.EmployeeId);
        entity.Property(e => e.Nss).HasMaxLength(15);
        entity.Property(e => e.TaxRegime).HasMaxLength(10);
        entity.Property(e => e.FiscalPostalCode).HasMaxLength(10);
        entity.Property(e => e.ImssSalary).HasColumnType("decimal(18,2)");
        entity.Property(e => e.Sdi).HasColumnType("decimal(18,2)");
        entity.Property(e => e.InfonavitRetentionValue).HasColumnType("decimal(18,2)");
    }
}

internal sealed class EmployeeDriverProfileConfiguration : IEntityTypeConfiguration<EmployeeDriverProfile>
{
    public void Configure(EntityTypeBuilder<EmployeeDriverProfile> entity)
    {
        entity.ToTable("EmployeeDriverProfiles", "Payroll");
        entity.HasKey(e => e.EmployeeId);
        entity.Property(e => e.LicenseNumber).HasMaxLength(50);
        entity.Property(e => e.LicenseType).HasMaxLength(50);
        entity.Property(e => e.DriverCategory).HasMaxLength(50);
        entity.Property(e => e.AssignedUnitPlate).HasMaxLength(20);
    }
}

internal sealed class EmployeeIncidentConfiguration : IEntityTypeConfiguration<EmployeeIncident>
{
    public void Configure(EntityTypeBuilder<EmployeeIncident> entity)
    {
        entity.ToTable("EmployeeIncidents", "Payroll");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.IncidentType).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Comments).HasMaxLength(500);
        entity.Property(e => e.ApprovedBy).HasMaxLength(100);
        entity.Property(e => e.DeductionOrBonusAmount).HasColumnType("decimal(18,2)");
    }
}

internal sealed class AssignmentOrderConfiguration : IEntityTypeConfiguration<AssignmentOrder>
{
    public void Configure(EntityTypeBuilder<AssignmentOrder> entity)
    {
        entity.ToTable("AssignmentOrders", "Fleet");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Serie).HasMaxLength(10).IsRequired();
        entity.Property(e => e.Folio).HasMaxLength(50).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
        entity.Property(e => e.TripType).HasMaxLength(50);
        entity.Property(e => e.Origin).HasMaxLength(150);
        entity.Property(e => e.Destination).HasMaxLength(150);

        entity.HasOne(e => e.Resources)
        .WithOne()
        .HasForeignKey<AssignmentOrderResources>(r => r.AssignmentOrderId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.Schedule)
        .WithOne()
        .HasForeignKey<AssignmentOrderSchedule>(s => s.AssignmentOrderId)
        .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.Tracking)
        .WithOne()
        .HasForeignKey<AssignmentOrderTracking>(t => t.AssignmentOrderId)
        .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class AssignmentOrderResourcesConfiguration : IEntityTypeConfiguration<AssignmentOrderResources>
{
    public void Configure(EntityTypeBuilder<AssignmentOrderResources> entity)
    {
        entity.ToTable("AssignmentOrderResources", "Fleet");
        entity.HasKey(e => e.AssignmentOrderId);
        entity.Property(e => e.Trailer1Number).HasMaxLength(50);
        entity.Property(e => e.Trailer2Number).HasMaxLength(50);
    }
}

internal sealed class AssignmentOrderScheduleConfiguration : IEntityTypeConfiguration<AssignmentOrderSchedule>
{
    public void Configure(EntityTypeBuilder<AssignmentOrderSchedule> entity)
    {
        entity.ToTable("AssignmentOrderSchedules", "Fleet");
        entity.HasKey(e => e.AssignmentOrderId);
    }
}

internal sealed class AssignmentOrderTrackingConfiguration : IEntityTypeConfiguration<AssignmentOrderTracking>
{
    public void Configure(EntityTypeBuilder<AssignmentOrderTracking> entity)
    {
        entity.ToTable("AssignmentOrderTrackings", "Fleet");
        entity.HasKey(e => e.AssignmentOrderId);
        entity.Property(e => e.CartaPorteFolio).HasMaxLength(50);
        entity.Property(e => e.CartaPorteStatus).HasMaxLength(50);
        entity.Property(e => e.EvidencesStatus).HasMaxLength(50);
    }
}

internal sealed class ScreenViewConfigurationConfiguration : IEntityTypeConfiguration<ScreenViewConfiguration>
{
    public void Configure(EntityTypeBuilder<ScreenViewConfiguration> entity)
    {
        entity.ToTable("ScreenViewConfigurations", "Master");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.ScreenKey).HasMaxLength(100).IsRequired();
        entity.Property(e => e.ViewName).HasMaxLength(150).IsRequired();
        entity.Property(e => e.LayoutJson).IsRequired();
    }
}
