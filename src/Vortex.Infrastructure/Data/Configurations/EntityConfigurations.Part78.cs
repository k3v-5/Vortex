using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data.Configurations;

internal sealed class EquipmentSerialNumberConfiguration : IEntityTypeConfiguration<EquipmentSerialNumber>
{
    public void Configure(EntityTypeBuilder<EquipmentSerialNumber> entity)
    {
        entity.ToTable("EquipmentSerialNumbers", "FleetEquipmentTaxonomy");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.SerialNumber).HasMaxLength(50).IsRequired();
        entity.Property(e => e.ComponentType).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Status).HasMaxLength(40).IsRequired();
        entity.Property(e => e.CurrentVehicleUnitNumber).HasMaxLength(50);
        entity.Property(e => e.CurrentVehicleVin).HasMaxLength(30);
        entity.HasIndex(e => new { e.CompanyId, e.SerialNumber });
        entity.HasIndex(e => new { e.CompanyId, e.SeriesId });
        entity.HasIndex(e => new { e.CompanyId, e.Status });
    }
}

internal sealed class CargoTypeCategoryConfiguration : IEntityTypeConfiguration<CargoTypeCategory>
{
    public void Configure(EntityTypeBuilder<CargoTypeCategory> entity)
    {
        entity.ToTable("CargoTypeCategories", "FleetEquipmentTaxonomy");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(40).IsRequired();
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SatClaveProdServDefault).HasMaxLength(20).IsRequired();
        entity.Property(e => e.TargetTemperatureMinCelsius).HasPrecision(6, 2);
        entity.Property(e => e.TargetTemperatureMaxCelsius).HasPrecision(6, 2);
        entity.Property(e => e.InsuranceRiskFactor).HasPrecision(8, 4);
        entity.HasIndex(e => new { e.CompanyId, e.Code });
    }
}

internal sealed class VehicleConfigurationTypeConfiguration : IEntityTypeConfiguration<VehicleConfigurationType>
{
    public void Configure(EntityTypeBuilder<VehicleConfigurationType> entity)
    {
        entity.ToTable("VehicleConfigurationTypes", "FleetEquipmentTaxonomy");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Code).HasMaxLength(30).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(150).IsRequired();
        entity.Property(e => e.SctNom012Classification).HasMaxLength(150).IsRequired();
        entity.Property(e => e.MaxGrossWeightTon).HasPrecision(8, 2);
        entity.HasIndex(e => new { e.CompanyId, e.Code });
    }
}

internal sealed class ModelYearFuelTargetConfiguration : IEntityTypeConfiguration<ModelYearFuelTarget>
{
    public void Configure(EntityTypeBuilder<ModelYearFuelTarget> entity)
    {
        entity.ToTable("ModelYearFuelTargets", "FleetEquipmentTaxonomy");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.EngineFamily).HasMaxLength(100).IsRequired();
        entity.Property(e => e.LoadedKmLiterTarget).HasPrecision(8, 2);
        entity.Property(e => e.EmptyKmLiterTarget).HasPrecision(8, 2);
        entity.Property(e => e.CombinedBaselineKmLiter).HasPrecision(8, 2);
        entity.Property(e => e.FuelBonusThresholdKmLiter).HasPrecision(8, 2);
        entity.Property(e => e.TariffPerKmChargeMxn).HasPrecision(18, 2);
        entity.Property(e => e.MaxToleratedDeviationPercent).HasPrecision(6, 2);
        entity.HasIndex(e => new { e.CompanyId, e.VehicleModelId, e.ModelYear });
    }
}

internal sealed class FuelPerformanceCategoryConfiguration : IEntityTypeConfiguration<FuelPerformanceCategory>
{
    public void Configure(EntityTypeBuilder<FuelPerformanceCategory> entity)
    {
        entity.ToTable("FuelPerformanceCategories", "FleetEquipmentTaxonomy");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
        entity.Property(e => e.Description).HasMaxLength(500);
        entity.HasIndex(e => new { e.CompanyId, e.Name });
    }
}

internal sealed class CountryRecordConfiguration : IEntityTypeConfiguration<CountryRecord>
{
    public void Configure(EntityTypeBuilder<CountryRecord> entity)
    {
        entity.ToTable("Countries", "GeographicTerritory");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class StateProvinceRecordConfiguration : IEntityTypeConfiguration<StateProvinceRecord>
{
    public void Configure(EntityTypeBuilder<StateProvinceRecord> entity)
    {
        entity.ToTable("StateProvinces", "GeographicTerritory");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.SatStateCode }).IsUnique();
    }
}

internal sealed class MunicipalityRecordConfiguration : IEntityTypeConfiguration<MunicipalityRecord>
{
    public void Configure(EntityTypeBuilder<MunicipalityRecord> entity)
    {
        entity.ToTable("Municipalities", "GeographicTerritory");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.StateProvinceId, e.SatMunicipalityCode });
    }
}

internal sealed class PostalCodeSettlementRecordConfiguration : IEntityTypeConfiguration<PostalCodeSettlementRecord>
{
    public void Configure(EntityTypeBuilder<PostalCodeSettlementRecord> entity)
    {
        entity.ToTable("PostalCodeSettlements", "GeographicTerritory");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.PostalCode });
    }
}

internal sealed class GeographicCoordinatesRecordConfiguration : IEntityTypeConfiguration<GeographicCoordinatesRecord>
{
    public void Configure(EntityTypeBuilder<GeographicCoordinatesRecord> entity)
    {
        entity.ToTable("GeographicCoordinates", "GeographicTerritory");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.EntityType, e.EntityReference });
    }
}

internal sealed class LogisticsCorridorRecordConfiguration : IEntityTypeConfiguration<LogisticsCorridorRecord>
{
    public void Configure(EntityTypeBuilder<LogisticsCorridorRecord> entity)
    {
        entity.ToTable("LogisticsCorridors", "GeographicTerritory");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class SoilTerrainTypeRecordConfiguration : IEntityTypeConfiguration<SoilTerrainTypeRecord>
{
    public void Configure(EntityTypeBuilder<SoilTerrainTypeRecord> entity)
    {
        entity.ToTable("SoilTerrainTypes", "GeographicTerritory");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class GeographicAddressRecordConfiguration : IEntityTypeConfiguration<GeographicAddressRecord>
{
    public void Configure(EntityTypeBuilder<GeographicAddressRecord> entity)
    {
        entity.ToTable("GeographicAddresses", "GeographicTerritory");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.TargetEntity, e.TargetEntityId });
    }
}

internal sealed class ComputerAssetConfiguration : IEntityTypeConfiguration<ComputerAsset>
{
    public void Configure(EntityTypeBuilder<ComputerAsset> entity)
    {
        entity.ToTable("ComputerAssets", "ItAssets");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.SerialNumber }).IsUnique();
    }
}

internal sealed class ComputerAccessoryConfiguration : IEntityTypeConfiguration<ComputerAccessory>
{
    public void Configure(EntityTypeBuilder<ComputerAccessory> entity)
    {
        entity.ToTable("ComputerAccessories", "ItAssets");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.AccessoryType });
    }
}

internal sealed class ComputerAssignmentConfiguration : IEntityTypeConfiguration<ComputerAssignment>
{
    public void Configure(EntityTypeBuilder<ComputerAssignment> entity)
    {
        entity.ToTable("ComputerAssignments", "ItAssets");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.WorkerId, e.Status });
    }
}

internal sealed class ComputerTypeConfiguration : IEntityTypeConfiguration<ComputerType>
{
    public void Configure(EntityTypeBuilder<ComputerType> entity)
    {
        entity.ToTable("ComputerTypes", "ItAssets");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class VehicleTechAccessoryConfiguration : IEntityTypeConfiguration<VehicleTechAccessory>
{
    public void Configure(EntityTypeBuilder<VehicleTechAccessory> entity)
    {
        entity.ToTable("VehicleTechAccessories", "ItAssets");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.UnitId });
    }
}

internal sealed class AssetInvoiceRecordConfiguration : IEntityTypeConfiguration<AssetInvoiceRecord>
{
    public void Configure(EntityTypeBuilder<AssetInvoiceRecord> entity)
    {
        entity.ToTable("AssetInvoiceRecords", "ItAssets");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.InvoiceFolio });
    }
}

internal sealed class DigitalFileVaultItemConfiguration : IEntityTypeConfiguration<DigitalFileVaultItem>
{
    public void Configure(EntityTypeBuilder<DigitalFileVaultItem> entity)
    {
        entity.ToTable("DigitalFileVaultItems", "ItAssets");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Sha256Checksum });
    }
}

internal sealed class SystemSecurityTokenConfiguration : IEntityTypeConfiguration<SystemSecurityToken>
{
    public void Configure(EntityTypeBuilder<SystemSecurityToken> entity)
    {
        entity.ToTable("SystemSecurityTokens", "ItAssets");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.TokenKey }).IsUnique();
    }
}

internal sealed class OvertimeWorkRecordConfiguration : IEntityTypeConfiguration<OvertimeWorkRecord>
{
    public void Configure(EntityTypeBuilder<OvertimeWorkRecord> entity)
    {
        entity.ToTable("OvertimeWorkRecords", "WorkforceAttendance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.ShiftDate });
    }
}

internal sealed class TeleworkHomeOfficeRecordConfiguration : IEntityTypeConfiguration<TeleworkHomeOfficeRecord>
{
    public void Configure(EntityTypeBuilder<TeleworkHomeOfficeRecord> entity)
    {
        entity.ToTable("TeleworkHomeOfficeRecords", "WorkforceAttendance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.WorkDate });
    }
}

internal sealed class TimeOffRequestRecordConfiguration : IEntityTypeConfiguration<TimeOffRequestRecord>
{
    public void Configure(EntityTypeBuilder<TimeOffRequestRecord> entity)
    {
        entity.ToTable("TimeOffRequestRecords", "WorkforceAttendance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.StartDate });
    }
}

internal sealed class BiometricAttendanceLogConfiguration : IEntityTypeConfiguration<BiometricAttendanceLog>
{
    public void Configure(EntityTypeBuilder<BiometricAttendanceLog> entity)
    {
        entity.ToTable("BiometricAttendanceLogs", "WorkforceAttendance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.EmployeeId, e.CheckTimestampUtc });
    }
}

internal sealed class PayrollCalendarWeekConfiguration : IEntityTypeConfiguration<PayrollCalendarWeek>
{
    public void Configure(EntityTypeBuilder<PayrollCalendarWeek> entity)
    {
        entity.ToTable("PayrollCalendarWeeks", "WorkforceAttendance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.FiscalYear, e.WeekNumber });
    }
}

internal sealed class PayrollDeductionDefinitionConfiguration : IEntityTypeConfiguration<PayrollDeductionDefinition>
{
    public void Configure(EntityTypeBuilder<PayrollDeductionDefinition> entity)
    {
        entity.ToTable("PayrollDeductionDefinitions", "WorkforceAttendance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class WorkforceGroupDeductionRuleConfiguration : IEntityTypeConfiguration<WorkforceGroupDeductionRule>
{
    public void Configure(EntityTypeBuilder<WorkforceGroupDeductionRule> entity)
    {
        entity.ToTable("WorkforceGroupDeductionRules", "WorkforceAttendance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.DeductionId, e.TargetGroupType });
    }
}

internal sealed class MinimumWageTabulatorConfiguration : IEntityTypeConfiguration<MinimumWageTabulator>
{
    public void Configure(EntityTypeBuilder<MinimumWageTabulator> entity)
    {
        entity.ToTable("MinimumWageTabulators", "WorkforceAttendance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.EffectiveDate });
    }
}

internal sealed class EmployeeSeparationReasonConfiguration : IEntityTypeConfiguration<EmployeeSeparationReason>
{
    public void Configure(EntityTypeBuilder<EmployeeSeparationReason> entity)
    {
        entity.ToTable("EmployeeSeparationReasons", "WorkforceAttendance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.Code }).IsUnique();
    }
}

internal sealed class OperationalIncidentRecordConfiguration : IEntityTypeConfiguration<OperationalIncidentRecord>
{
    public void Configure(EntityTypeBuilder<OperationalIncidentRecord> entity)
    {
        entity.ToTable("OperationalIncidentRecords", "WorkforceAttendance");
        entity.HasKey(e => e.Id);
        entity.HasIndex(e => new { e.CompanyId, e.IncidentType, e.Severity });
    }
}
