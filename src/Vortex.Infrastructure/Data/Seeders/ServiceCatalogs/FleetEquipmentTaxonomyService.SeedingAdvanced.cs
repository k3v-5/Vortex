using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class FleetEquipmentTaxonomyService
{
    private async Task SeedAdvancedTaxonomyAsync(
        int companyId,
        VehicleModel mod1,
        VehicleModel mod2,
        ProductFamily f1,
        CancellationToken ct)
    {
        var s1 = new EquipmentSeries
        {
            CompanyId = companyId,
            VehicleModelId = mod1.Id,
            SeriesCode = "SER-KW-2025-A",
            ProductionYear = 2025,
            ChassisPrefix = "3AK",
            PowertrainConfiguration = "PACCAR MX-13 455HP + Eaton Fuller Automated 12-Speed",
            ListPriceMxn = 3850000m,
            BaseWarrantyMonths = 36,
            BaseWarrantyKm = 400000,
            EmissionStandard = "EURO_VI",
            Status = "ACTIVA",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var s2 = new EquipmentSeries
        {
            CompanyId = companyId,
            VehicleModelId = mod2.Id,
            SeriesCode = "SER-FL-2025-X",
            ProductionYear = 2025,
            ChassisPrefix = "1FU",
            PowertrainConfiguration = "Detroit DD15 455HP + DT12 Automated Transmission",
            ListPriceMxn = 3920000m,
            BaseWarrantyMonths = 36,
            BaseWarrantyKm = 400000,
            EmissionStandard = "EURO_VI",
            Status = "ACTIVA",
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        await _dbContext.EquipmentSeries.AddRangeAsync(new[] { s1, s2 }, ct);
        await _dbContext.SaveChangesAsync(ct);

        var sn1 = new EquipmentSerialNumber
        {
            CompanyId = companyId,
            SeriesId = s1.Id,
            ProductFamilyId = f1.Id,
            SerialNumber = "3AKJHHDX9SS12001",
            ComponentType = "CHASIS",
            Status = "INSTALADO_EN_UNIDAD",
            CurrentVehicleUnitNumber = "T-101",
            CurrentVehicleVin = "3AKJHHDX9SS12001A",
            ManufactureDateUtc = DateTime.UtcNow.AddMonths(-10),
            InstallationDateUtc = DateTime.UtcNow.AddMonths(-9),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var sn2 = new EquipmentSerialNumber
        {
            CompanyId = companyId,
            SeriesId = s2.Id,
            ProductFamilyId = f1.Id,
            SerialNumber = "1FUJGLDR7SL45012",
            ComponentType = "CHASIS",
            Status = "INSTALADO_EN_UNIDAD",
            CurrentVehicleUnitNumber = "T-102",
            CurrentVehicleVin = "1FUJGLDR7SL45012B",
            ManufactureDateUtc = DateTime.UtcNow.AddMonths(-8),
            InstallationDateUtc = DateTime.UtcNow.AddMonths(-7),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var sn3 = new EquipmentSerialNumber
        {
            CompanyId = companyId,
            SeriesId = s1.Id,
            ProductFamilyId = f1.Id,
            SerialNumber = "CUM-X15-88291001",
            ComponentType = "MOTOR",
            Status = "DISPONIBLE_STOCK",
            CurrentVehicleUnitNumber = null,
            CurrentVehicleVin = null,
            ManufactureDateUtc = DateTime.UtcNow.AddMonths(-4),
            InstallationDateUtc = null,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        await _dbContext.EquipmentSerialNumbers.AddRangeAsync(new[] { sn1, sn2, sn3 }, ct);

        var c1 = new CargoTypeCategory
        {
            CompanyId = companyId,
            Code = "CARGA-SECA",
            Name = "Carga General Seca Paletizada y Envasada",
            SatClaveProdServDefault = "78101802",
            RequiresHazmatEndorsement = false,
            RequiresTemperatureControl = false,
            TargetTemperatureMinCelsius = null,
            TargetTemperatureMaxCelsius = null,
            RequiresSanitaryWashingCertificate = false,
            InsuranceRiskFactor = 1.0m,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var c2 = new CargoTypeCategory
        {
            CompanyId = companyId,
            Code = "CARGA-REFRIG",
            Name = "Alimentos Perecederos / Congelados Cadena de Frío",
            SatClaveProdServDefault = "78101802",
            RequiresHazmatEndorsement = false,
            RequiresTemperatureControl = true,
            TargetTemperatureMinCelsius = -22.0m,
            TargetTemperatureMaxCelsius = 4.0m,
            RequiresSanitaryWashingCertificate = true,
            InsuranceRiskFactor = 1.35m,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var c3 = new CargoTypeCategory
        {
            CompanyId = companyId,
            Code = "HAZMAT-QUIM",
            Name = "Materiales y Residuos Peligrosos (HAZMAT Clases 3, 8 y 9)",
            SatClaveProdServDefault = "78101802",
            RequiresHazmatEndorsement = true,
            RequiresTemperatureControl = false,
            TargetTemperatureMinCelsius = null,
            TargetTemperatureMaxCelsius = null,
            RequiresSanitaryWashingCertificate = true,
            InsuranceRiskFactor = 2.20m,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        await _dbContext.CargoTypeCategories.AddRangeAsync(new[] { c1, c2, c3 }, ct);

        var v1 = new VehicleConfigurationType
        {
            CompanyId = companyId,
            Code = "T3-S2",
            Description = "Tractocamión articulado 3 ejes con Semirremolque 2 ejes",
            SctNom012Classification = "NOM-012-SCT-2-2017 Articulado Sencillo Carga General",
            MaxGrossWeightTon = 46.5m,
            TotalAxles = 5,
            TotalTires = 18,
            AllowsDoubleArticulatedFull = false,
            RequiresSctSpecialPermit = false,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var v2 = new VehicleConfigurationType
        {
            CompanyId = companyId,
            Code = "T3-S3",
            Description = "Tractocamión articulado 3 ejes con Semirremolque 3 ejes (Pesado)",
            SctNom012Classification = "NOM-012-SCT-2-2017 Articulado Sencillo Carga Pesada",
            MaxGrossWeightTon = 50.0m,
            TotalAxles = 6,
            TotalTires = 22,
            AllowsDoubleArticulatedFull = false,
            RequiresSctSpecialPermit = false,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var v3 = new VehicleConfigurationType
        {
            CompanyId = companyId,
            Code = "T3-S2-R4",
            Description = "Tractocamión doblemente articulado Full (T3-S2-R4 con Dolly H)",
            SctNom012Classification = "NOM-012-SCT-2-2017 Doble Articulado Full Diferenciado",
            MaxGrossWeightTon = 66.5m,
            TotalAxles = 9,
            TotalTires = 34,
            AllowsDoubleArticulatedFull = true,
            RequiresSctSpecialPermit = true,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        await _dbContext.VehicleConfigurationTypes.AddRangeAsync(new[] { v1, v2, v3 }, ct);

        var ft1 = new ModelYearFuelTarget
        {
            CompanyId = companyId,
            VehicleModelId = mod1.Id,
            ModelYear = 2025,
            EngineFamily = "PACCAR MX-13 455HP Euro VI",
            LoadedKmLiterTarget = 2.65m,
            EmptyKmLiterTarget = 3.45m,
            CombinedBaselineKmLiter = 2.95m,
            FuelBonusThresholdKmLiter = 3.10m,
            TariffPerKmChargeMxn = 18.50m,
            MaxToleratedDeviationPercent = 5.0m,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        var ft2 = new ModelYearFuelTarget
        {
            CompanyId = companyId,
            VehicleModelId = mod2.Id,
            ModelYear = 2025,
            EngineFamily = "Detroit DD15 Gen 5 455HP",
            LoadedKmLiterTarget = 2.70m,
            EmptyKmLiterTarget = 3.50m,
            CombinedBaselineKmLiter = 3.00m,
            FuelBonusThresholdKmLiter = 3.15m,
            TariffPerKmChargeMxn = 18.25m,
            MaxToleratedDeviationPercent = 5.0m,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        await _dbContext.ModelYearFuelTargets.AddRangeAsync(new[] { ft1, ft2 }, ct);
        await _dbContext.SaveChangesAsync(ct);
    }
}
