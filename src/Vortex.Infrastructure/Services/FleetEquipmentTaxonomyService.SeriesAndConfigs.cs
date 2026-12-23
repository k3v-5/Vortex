using Vortex.Application.Features.FleetEquipmentTaxonomy.DTOs;
using Vortex.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class FleetEquipmentTaxonomyService
{
    public async Task<IReadOnlyList<EquipmentSeriesDto>> GetEquipmentSeriesAsync(int companyId, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = from s in _dbContext.EquipmentSeries
                    join vm in _dbContext.VehicleModels on s.VehicleModelId equals vm.Id into gj
                    from vm in gj.DefaultIfEmpty()
                    where s.CompanyId == companyId
                    orderby s.ProductionYear descending, s.SeriesCode
                    select new EquipmentSeriesDto(
                        s.Id,
                        s.CompanyId,
                        s.VehicleModelId,
                        vm != null ? vm.CommercialName : "N/D",
                        s.SeriesCode,
                        s.ProductionYear,
                        s.ChassisPrefix,
                        s.PowertrainConfiguration,
                        s.ListPriceMxn,
                        s.BaseWarrantyMonths,
                        s.BaseWarrantyKm,
                        s.EmissionStandard,
                        s.Status,
                        s.IsActive
                    );

        return await query.ToListAsync(ct);
    }

    public async Task<EquipmentSeriesDto?> GetEquipmentSeriesByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var query = from s in _dbContext.EquipmentSeries
                    join vm in _dbContext.VehicleModels on s.VehicleModelId equals vm.Id into gj
                    from vm in gj.DefaultIfEmpty()
                    where s.Id == id && s.CompanyId == companyId
                    select new EquipmentSeriesDto(
                        s.Id,
                        s.CompanyId,
                        s.VehicleModelId,
                        vm != null ? vm.CommercialName : "N/D",
                        s.SeriesCode,
                        s.ProductionYear,
                        s.ChassisPrefix,
                        s.PowertrainConfiguration,
                        s.ListPriceMxn,
                        s.BaseWarrantyMonths,
                        s.BaseWarrantyKm,
                        s.EmissionStandard,
                        s.Status,
                        s.IsActive
                    );

        return await query.FirstOrDefaultAsync(ct);
    }

    public async Task<EquipmentSeriesDto> CreateEquipmentSeriesAsync(CreateEquipmentSeriesRequest request, CancellationToken ct = default)
    {
        var entity = new EquipmentSeries
        {
            CompanyId = request.CompanyId,
            VehicleModelId = request.VehicleModelId,
            SeriesCode = request.SeriesCode.Trim().ToUpperInvariant(),
            ProductionYear = request.ProductionYear,
            ChassisPrefix = request.ChassisPrefix.Trim().ToUpperInvariant(),
            PowertrainConfiguration = request.PowertrainConfiguration.Trim(),
            ListPriceMxn = request.ListPriceMxn,
            BaseWarrantyMonths = request.BaseWarrantyMonths,
            BaseWarrantyKm = request.BaseWarrantyKm,
            EmissionStandard = request.EmissionStandard.Trim().ToUpperInvariant(),
            Status = request.Status.Trim().ToUpperInvariant(),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        await _dbContext.EquipmentSeries.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);

        return (await GetEquipmentSeriesByIdAsync(entity.Id, entity.CompanyId, ct))!;
    }

    public async Task<IReadOnlyList<EquipmentSerialNumberDto>> GetSerialNumbersAsync(int companyId, int? seriesId = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = from sn in _dbContext.EquipmentSerialNumbers
                    join s in _dbContext.EquipmentSeries on sn.SeriesId equals s.Id into gjS
                    from s in gjS.DefaultIfEmpty()
                    join f in _dbContext.ProductFamilies on sn.ProductFamilyId equals f.Id into gjF
                    from f in gjF.DefaultIfEmpty()
                    where sn.CompanyId == companyId && (!seriesId.HasValue || sn.SeriesId == seriesId.Value)
                    orderby sn.SerialNumber
                    select new EquipmentSerialNumberDto(
                        sn.Id,
                        sn.CompanyId,
                        sn.SeriesId,
                        s != null ? s.SeriesCode : "N/D",
                        sn.ProductFamilyId,
                        f != null ? f.Name : null,
                        sn.SerialNumber,
                        sn.ComponentType,
                        sn.Status,
                        sn.CurrentVehicleUnitNumber,
                        sn.CurrentVehicleVin,
                        sn.ManufactureDateUtc,
                        sn.InstallationDateUtc,
                        sn.IsActive
                    );

        return await query.ToListAsync(ct);
    }

    public async Task<EquipmentSerialNumberDto> RegisterSerialNumberAsync(RegisterSerialNumberRequest request, CancellationToken ct = default)
    {
        var entity = new EquipmentSerialNumber
        {
            CompanyId = request.CompanyId,
            SeriesId = request.SeriesId,
            ProductFamilyId = request.ProductFamilyId,
            SerialNumber = request.SerialNumber.Trim().ToUpperInvariant(),
            ComponentType = request.ComponentType.Trim().ToUpperInvariant(),
            Status = request.Status.Trim().ToUpperInvariant(),
            CurrentVehicleUnitNumber = request.CurrentVehicleUnitNumber?.Trim(),
            CurrentVehicleVin = request.CurrentVehicleVin?.Trim().ToUpperInvariant(),
            ManufactureDateUtc = request.ManufactureDateUtc,
            InstallationDateUtc = string.IsNullOrEmpty(request.CurrentVehicleUnitNumber) ? null : DateTime.UtcNow,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        await _dbContext.EquipmentSerialNumbers.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);

        var list = await GetSerialNumbersAsync(entity.CompanyId, entity.SeriesId, ct);
        return list.First(x => x.Id == entity.Id);
    }

    public async Task<IReadOnlyList<CargoTypeCategoryDto>> GetCargoTypesAsync(int companyId, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var list = await _dbContext.CargoTypeCategories
            .Where(c => c.CompanyId == companyId)
            .OrderBy(c => c.Name)
            .ToListAsync(ct);

        return list.Select(c => new CargoTypeCategoryDto(
            c.Id,
            c.CompanyId,
            c.Code,
            c.Name,
            c.SatClaveProdServDefault,
            c.RequiresHazmatEndorsement,
            c.RequiresTemperatureControl,
            c.TargetTemperatureMinCelsius,
            c.TargetTemperatureMaxCelsius,
            c.RequiresSanitaryWashingCertificate,
            c.InsuranceRiskFactor,
            c.IsActive
        )).ToList();
    }

    public async Task<CargoTypeCategoryDto> CreateCargoTypeAsync(CreateCargoTypeRequest request, CancellationToken ct = default)
    {
        var entity = new CargoTypeCategory
        {
            CompanyId = request.CompanyId,
            Code = request.Code.Trim().ToUpperInvariant(),
            Name = request.Name.Trim(),
            SatClaveProdServDefault = request.SatClaveProdServDefault.Trim(),
            RequiresHazmatEndorsement = request.RequiresHazmatEndorsement,
            RequiresTemperatureControl = request.RequiresTemperatureControl,
            TargetTemperatureMinCelsius = request.TargetTemperatureMinCelsius,
            TargetTemperatureMaxCelsius = request.TargetTemperatureMaxCelsius,
            RequiresSanitaryWashingCertificate = request.RequiresSanitaryWashingCertificate,
            InsuranceRiskFactor = request.InsuranceRiskFactor,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        await _dbContext.CargoTypeCategories.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);

        return new CargoTypeCategoryDto(
            entity.Id,
            entity.CompanyId,
            entity.Code,
            entity.Name,
            entity.SatClaveProdServDefault,
            entity.RequiresHazmatEndorsement,
            entity.RequiresTemperatureControl,
            entity.TargetTemperatureMinCelsius,
            entity.TargetTemperatureMaxCelsius,
            entity.RequiresSanitaryWashingCertificate,
            entity.InsuranceRiskFactor,
            entity.IsActive
        );
    }

    public async Task<IReadOnlyList<VehicleConfigurationTypeDto>> GetVehicleConfigurationsAsync(int companyId, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var list = await _dbContext.VehicleConfigurationTypes
            .Where(v => v.CompanyId == companyId)
            .OrderBy(v => v.Code)
            .ToListAsync(ct);

        return list.Select(v => new VehicleConfigurationTypeDto(
            v.Id,
            v.CompanyId,
            v.Code,
            v.Description,
            v.SctNom012Classification,
            v.MaxGrossWeightTon,
            v.TotalAxles,
            v.TotalTires,
            v.AllowsDoubleArticulatedFull,
            v.RequiresSctSpecialPermit,
            v.IsActive
        )).ToList();
    }

    public async Task<VehicleConfigurationTypeDto> CreateVehicleConfigurationAsync(CreateVehicleConfigRequest request, CancellationToken ct = default)
    {
        var entity = new VehicleConfigurationType
        {
            CompanyId = request.CompanyId,
            Code = request.Code.Trim().ToUpperInvariant(),
            Description = request.Description.Trim(),
            SctNom012Classification = request.SctNom012Classification.Trim(),
            MaxGrossWeightTon = request.MaxGrossWeightTon,
            TotalAxles = request.TotalAxles,
            TotalTires = request.TotalTires,
            AllowsDoubleArticulatedFull = request.AllowsDoubleArticulatedFull,
            RequiresSctSpecialPermit = request.RequiresSctSpecialPermit,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        await _dbContext.VehicleConfigurationTypes.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);

        return new VehicleConfigurationTypeDto(
            entity.Id,
            entity.CompanyId,
            entity.Code,
            entity.Description,
            entity.SctNom012Classification,
            entity.MaxGrossWeightTon,
            entity.TotalAxles,
            entity.TotalTires,
            entity.AllowsDoubleArticulatedFull,
            entity.RequiresSctSpecialPermit,
            entity.IsActive
        );
    }

    public async Task<IReadOnlyList<ModelYearFuelTargetDto>> GetModelYearFuelTargetsAsync(int companyId, int? vehicleModelId = null, CancellationToken ct = default)
    {
        await EnsureSeedDataAsync(companyId, ct);

        var query = from ft in _dbContext.ModelYearFuelTargets
                    join vm in _dbContext.VehicleModels on ft.VehicleModelId equals vm.Id into gj
                    from vm in gj.DefaultIfEmpty()
                    where ft.CompanyId == companyId && (!vehicleModelId.HasValue || ft.VehicleModelId == vehicleModelId.Value)
                    orderby ft.ModelYear descending
                    select new ModelYearFuelTargetDto(
                        ft.Id,
                        ft.CompanyId,
                        ft.VehicleModelId,
                        vm != null ? vm.CommercialName : "N/D",
                        ft.ModelYear,
                        ft.EngineFamily,
                        ft.LoadedKmLiterTarget,
                        ft.EmptyKmLiterTarget,
                        ft.CombinedBaselineKmLiter,
                        ft.FuelBonusThresholdKmLiter,
                        ft.TariffPerKmChargeMxn,
                        ft.MaxToleratedDeviationPercent,
                        ft.IsActive
                    );

        return await query.ToListAsync(ct);
    }

    public async Task<ModelYearFuelTargetDto> CreateModelYearFuelTargetAsync(CreateModelYearFuelTargetRequest request, CancellationToken ct = default)
    {
        var entity = new ModelYearFuelTarget
        {
            CompanyId = request.CompanyId,
            VehicleModelId = request.VehicleModelId,
            ModelYear = request.ModelYear,
            EngineFamily = request.EngineFamily.Trim(),
            LoadedKmLiterTarget = request.LoadedKmLiterTarget,
            EmptyKmLiterTarget = request.EmptyKmLiterTarget,
            CombinedBaselineKmLiter = request.CombinedBaselineKmLiter,
            FuelBonusThresholdKmLiter = request.FuelBonusThresholdKmLiter,
            TariffPerKmChargeMxn = request.TariffPerKmChargeMxn,
            MaxToleratedDeviationPercent = request.MaxToleratedDeviationPercent,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        await _dbContext.ModelYearFuelTargets.AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);

        var list = await GetModelYearFuelTargetsAsync(entity.CompanyId, entity.VehicleModelId, ct);
        return list.First(x => x.Id == entity.Id);
    }
}
