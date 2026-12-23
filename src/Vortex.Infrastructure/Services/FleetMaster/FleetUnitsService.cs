using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.FleetMaster.DTOs;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services.FleetMaster;

public sealed class FleetUnitsService
{
    private readonly VortexDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger _logger;
    private readonly IValidator<CreateUnitRequest> _createUnitValidator;
    private readonly IValidator<UpdateUnitRequest> _updateUnitValidator;

    public FleetUnitsService(
        VortexDbContext context,
        ITenantContext tenantContext,
        ILogger logger,
        IValidator<CreateUnitRequest> createUnitValidator,
        IValidator<UpdateUnitRequest> updateUnitValidator)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _createUnitValidator = createUnitValidator ?? throw new ArgumentNullException(nameof(createUnitValidator));
        _updateUnitValidator = updateUnitValidator ?? throw new ArgumentNullException(nameof(updateUnitValidator));
    }

    public async Task<Result<IReadOnlyList<UnitSummaryDto>>> GetUnitsAsync(
        int? companyId = null, string? status = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _context.Units
                .Include(u => u.Insurance)
                .Include(u => u.Telemetry)
                .AsNoTracking();

            var targetCompanyId = companyId is > 0 ? companyId.Value : _tenantContext.CurrentCompanyId;
            if (targetCompanyId > 0)
                query = query.Where(u => u.CompanyId == targetCompanyId);

            if (!string.IsNullOrWhiteSpace(status))
            {
                var upperStatus = status.Trim().ToUpperInvariant();
                query = query.Where(u => u.Status == upperStatus);
            }

            var units = await query.OrderBy(u => u.EconomicNumber).ToListAsync(cancellationToken);
            var dtos = units.Select(u =>
            {
                var daysUntilCivil = u.Insurance?.CivilPolicyExpiryDate.HasValue == true
                    ? (int)(u.Insurance.CivilPolicyExpiryDate.Value.Date - DateTime.UtcNow.Date).TotalDays
                    : 0;

                return new UnitSummaryDto(
                    u.Id, u.CompanyId, u.EconomicNumber, u.Vin, u.Plate, u.Brand, u.ModelYear,
                    u.UnitType, u.Status, u.Insurance?.CivilInsuranceCompany, u.Insurance?.CivilPolicyNumber,
                    u.Insurance?.CivilPolicyExpiryDate, daysUntilCivil, u.Telemetry?.CurrentOdometerKm ?? 0m, u.CreatedAtUtc);
            }).ToList();

            return Result<IReadOnlyList<UnitSummaryDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar catálogo de unidades.");
            return Result<IReadOnlyList<UnitSummaryDto>>.Failure("Error al consultar unidades.");
        }
    }

    public async Task<Result<UnitDetailDto>> GetUnitByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var unit = await _context.Units
                .Include(u => u.Specification)
                .Include(u => u.Insurance)
                .Include(u => u.SctInspection)
                .Include(u => u.Telemetry)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

            return unit == null
                ? Result<UnitDetailDto>.Failure($"Unidad con ID {id} no encontrada.")
                : Result<UnitDetailDto>.Success(MapToDetailDto(unit));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener detalle de la unidad {UnitId}.", id);
            return Result<UnitDetailDto>.Failure("Error al obtener unidad.");
        }
    }

    public async Task<Result<UnitDetailDto>> CreateUnitAsync(CreateUnitRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _createUnitValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<UnitDetailDto>.Failure($"Validación fallida: {string.Join("; ", validation.Errors.Select(e => e.ErrorMessage))}");

        try
        {
            var targetCompanyId = request.CompanyId > 0
                ? request.CompanyId
                : (_tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 0);

            if (await _context.Units.AnyAsync(u => u.CompanyId == targetCompanyId && u.EconomicNumber == request.EconomicNumber.Trim(), cancellationToken))
                return Result<UnitDetailDto>.Failure($"El número económico '{request.EconomicNumber}' ya existe para la empresa {targetCompanyId}.");

            var existingUnitWithVin = await _context.Units
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.CompanyId == targetCompanyId && u.Vin == request.Vin.Trim().ToUpperInvariant(), cancellationToken);

            if (existingUnitWithVin != null)
            {
                return existingUnitWithVin.IsDeleted
                    ? Result<UnitDetailDto>.Failure($"Regla de Flota (stp_Unidades_ValidaMismoVIN_v1): La unidad ID {existingUnitWithVin.Id} (Económico '{existingUnitWithVin.EconomicNumber}') ya existe en el sistema con ese VIN pero se encuentra dada de baja. Debe reactivarla.")
                    : Result<UnitDetailDto>.Failure($"Regla de Flota (stp_Unidades_ValidaMismoVIN_v1): Este VIN '{request.Vin}' ya existe registrado en la unidad ID: {existingUnitWithVin.Id}.");
            }

            var existingUnitWithPlate = await _context.Units
                .FirstOrDefaultAsync(u => u.Plate == request.Plate.Trim().ToUpperInvariant(), cancellationToken);

            if (existingUnitWithPlate != null)
                return Result<UnitDetailDto>.Failure($"Regla de Flota (stp_ValidaPlacaSerieUnidad): La Placa '{request.Plate}' capturada ya se cuenta registrada en otra unidad (ID: {existingUnitWithPlate.Id}).");

            var unit = new Unit
            {
                CompanyId = targetCompanyId,
                EconomicNumber = request.EconomicNumber.Trim().ToUpperInvariant(),
                Vin = request.Vin.Trim().ToUpperInvariant(),
                Plate = request.Plate.Trim().ToUpperInvariant(),
                Brand = request.Brand.Trim(),
                ModelYear = request.ModelYear,
                UnitType = request.UnitType.Trim().ToUpperInvariant(),
                Status = request.Status.Trim().ToUpperInvariant(),
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = !string.IsNullOrWhiteSpace(_tenantContext.CurrentUser) ? _tenantContext.CurrentUser : "SYSTEM",
                Specification = new UnitSpecification
                {
                    EngineBrand = request.EngineBrand ?? "CUMMINS",
                    EngineModel = request.EngineModel ?? "ISX15",
                    SctVehicleConfiguration = request.SctVehicleConfiguration ?? "T3S2",
                    GrossVehicleWeightKg = request.GrossVehicleWeightKg > 0 ? request.GrossVehicleWeightKg : 48500m
                },
                Insurance = new UnitInsurance
                {
                    CivilInsuranceCompany = request.CivilInsuranceCompany ?? "QUALITAS",
                    CivilPolicyNumber = request.CivilPolicyNumber ?? "POL-CIV-001",
                    CivilPolicyExpiryDate = request.CivilPolicyExpiryDate ?? DateTime.UtcNow.AddYears(1),
                    CargoInsuranceCompany = request.CargoInsuranceCompany ?? "GNP",
                    CargoPolicyNumber = request.CargoPolicyNumber ?? "POL-CARGA-001",
                    CargoPolicyExpiryDate = request.CargoPolicyExpiryDate ?? DateTime.UtcNow.AddYears(1),
                    EnvironmentalInsuranceCompany = request.EnvironmentalInsuranceCompany ?? "CHUBB",
                    EnvironmentalPolicyNumber = request.EnvironmentalPolicyNumber ?? "POL-ENV-001",
                    EnvironmentalPolicyExpiryDate = request.EnvironmentalPolicyExpiryDate ?? DateTime.UtcNow.AddYears(1)
                },
                SctInspection = new UnitSctInspection
                {
                    SctPermitNumber = request.SctPermitNumber ?? "SCT-FED-001",
                    MechanicalInspectionExpiryDate = request.MechanicalInspectionExpiryDate ?? DateTime.UtcNow.AddMonths(6)
                },
                Telemetry = new UnitTelemetry
                {
                    GpsProvider = request.GpsProvider ?? "OMNITRACS",
                    GpsDeviceId = request.GpsDeviceId ?? $"GPS-{request.EconomicNumber.Trim().ToUpperInvariant()}",
                    CurrentOdometerKm = request.CurrentOdometerKm,
                    LastPingAtUtc = DateTime.UtcNow
                }
            };

            _context.Units.Add(unit);
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Unidad {EconomicNumber} creada exitosamente con ID {UnitId}.", unit.EconomicNumber, unit.Id);
            return Result<UnitDetailDto>.Success(MapToDetailDto(unit));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear la unidad {EconomicNumber}.", request.EconomicNumber);
            return Result<UnitDetailDto>.Failure("Error al crear unidad.");
        }
    }

    public async Task<Result<UnitDetailDto>> UpdateUnitAsync(int id, UpdateUnitRequest request, CancellationToken cancellationToken = default)
    {
        var validation = await _updateUnitValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result<UnitDetailDto>.Failure($"Validación fallida: {string.Join("; ", validation.Errors.Select(e => e.ErrorMessage))}");

        try
        {
            var unit = await _context.Units
                .Include(u => u.Specification).Include(u => u.Insurance).Include(u => u.SctInspection).Include(u => u.Telemetry)
                .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

            if (unit == null)
                return Result<UnitDetailDto>.Failure($"Unidad con ID {id} no encontrada.");

            var existingUnitWithPlate = await _context.Units
                .FirstOrDefaultAsync(u => u.Id != id && u.Plate == request.Plate.Trim().ToUpperInvariant(), cancellationToken);

            if (existingUnitWithPlate != null)
                return Result<UnitDetailDto>.Failure($"Regla de Flota (stp_ValidaPlacaSerieUnidad): La Placa '{request.Plate}' capturada ya se cuenta registrada en otra unidad (ID: {existingUnitWithPlate.Id}).");

            unit.Plate = request.Plate.Trim().ToUpperInvariant();
            unit.Brand = request.Brand.Trim();
            unit.ModelYear = request.ModelYear;
            unit.Status = request.Status.Trim().ToUpperInvariant();
            unit.UpdatedAtUtc = DateTime.UtcNow;
            unit.UpdatedBy = !string.IsNullOrWhiteSpace(_tenantContext.CurrentUser) ? _tenantContext.CurrentUser : "SYSTEM";

            if (unit.Telemetry != null && request.CurrentOdometerKm > 0)
                unit.Telemetry.CurrentOdometerKm = request.CurrentOdometerKm;

            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Unidad {EconomicNumber} (ID {UnitId}) actualizada.", unit.EconomicNumber, unit.Id);
            return Result<UnitDetailDto>.Success(MapToDetailDto(unit));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar la unidad con ID {UnitId}.", id);
            return Result<UnitDetailDto>.Failure("Error al actualizar unidad.");
        }
    }

    public async Task<Result<bool>> DeleteUnitAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var unit = await _context.Units.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
            if (unit == null)
                return Result<bool>.Failure($"Unidad con ID {id} no encontrada.");

            var activeTrips = await _context.TripDispatchAuthorizations
                .AnyAsync(d => d.TractorUnitCode == unit.EconomicNumber && d.Status == TripDispatchStatus.DespachadoEnRuta && !d.IsDeleted, cancellationToken);

            if (activeTrips)
                return Result<bool>.Failure($"Regla de Flota (stp_ValidaUnidadEnViajes): No se puede eliminar la unidad '{unit.EconomicNumber}', tiene bitácoras de viaje activas en ruta. Favor de revisar.");

            unit.IsDeleted = true;
            unit.DeletedAtUtc = DateTime.UtcNow;
            unit.DeletedBy = !string.IsNullOrWhiteSpace(_tenantContext.CurrentUser) ? _tenantContext.CurrentUser : "SYSTEM";
            unit.Status = "BAJA";

            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Unidad {EconomicNumber} (ID {UnitId}) dada de baja exitosamente.", unit.EconomicNumber, unit.Id);
            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar unidad ID {UnitId}.", id);
            return Result<bool>.Failure("Error al eliminar unidad.");
        }
    }

    public async Task<Result<UnitDetailDto>> ReactivateUnitAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            int? tenantScopeId = _tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : null;
            var unit = await _context.Units
                .IgnoreQueryFilters()
                .Include(u => u.Specification).Include(u => u.Insurance).Include(u => u.SctInspection).Include(u => u.Telemetry)
                .FirstOrDefaultAsync(u => u.Id == id && (tenantScopeId == null || u.CompanyId == tenantScopeId.Value), cancellationToken);

            if (unit == null)
                return Result<UnitDetailDto>.Failure($"Unidad con ID {id} no encontrada.");

            if (!unit.IsDeleted)
                return Result<UnitDetailDto>.Failure($"La unidad '{unit.EconomicNumber}' no se encuentra dada de baja.");

            unit.IsDeleted = false;
            unit.DeletedAtUtc = null;
            unit.DeletedBy = null;
            unit.Status = "DISPONIBLE";
            unit.UpdatedAtUtc = DateTime.UtcNow;
            unit.UpdatedBy = !string.IsNullOrWhiteSpace(_tenantContext.CurrentUser) ? _tenantContext.CurrentUser : "SYSTEM";

            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Unidad {EconomicNumber} (ID {UnitId}) reactivada exitosamente.", unit.EconomicNumber, unit.Id);
            return Result<UnitDetailDto>.Success(MapToDetailDto(unit));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al reactivar unidad ID {UnitId}.", id);
            return Result<UnitDetailDto>.Failure("Error al reactivar unidad.");
        }
    }

    internal static UnitDetailDto MapToDetailDto(Unit unit)
    {
        var now = DateTime.UtcNow.Date;
        var specDto = unit.Specification != null ? new UnitSpecificationDto(
            unit.Specification.EngineBrand, unit.Specification.EngineModel, unit.Specification.EngineSerialNumber,
            unit.Specification.TransmissionType, unit.Specification.DifferentialRatio, unit.Specification.SuspensionType,
            unit.Specification.FuelTankCapacityLiters, unit.Specification.GrossVehicleWeightKg, unit.Specification.TireSize,
            unit.Specification.SctVehicleConfiguration) : null;

        var insDto = unit.Insurance != null ? new UnitInsuranceDto(
            unit.Insurance.CivilInsuranceCompany, unit.Insurance.CivilPolicyNumber, unit.Insurance.CivilPolicyExpiryDate,
            unit.Insurance.CargoInsuranceCompany, unit.Insurance.CargoPolicyNumber, unit.Insurance.CargoPolicyExpiryDate,
            unit.Insurance.EnvironmentalInsuranceCompany, unit.Insurance.EnvironmentalPolicyNumber, unit.Insurance.EnvironmentalPolicyExpiryDate,
            unit.Insurance.AnnualInsurancePremium, unit.Insurance.IsCivilValid(now), unit.Insurance.IsCargoValid(now), unit.Insurance.IsEnvironmentalValid(now)) : null;

        var sctDto = unit.SctInspection != null ? new UnitSctInspectionDto(
            unit.SctInspection.SctPermitType, unit.SctInspection.SctPermitNumber, unit.SctInspection.MechanicalInspectionDate,
            unit.SctInspection.MechanicalInspectionExpiryDate, unit.SctInspection.EnvironmentalInspectionDate,
            unit.SctInspection.EnvironmentalInspectionExpiryDate, unit.SctInspection.CirculationCardExpiryDate,
            unit.SctInspection.IsMechanicalValid(now), unit.SctInspection.IsEnvironmentalValid(now)) : null;

        var telDto = unit.Telemetry != null ? new UnitTelemetryDto(
            unit.Telemetry.GpsProvider, unit.Telemetry.GpsDeviceId, unit.Telemetry.CurrentOdometerKm,
            unit.Telemetry.MaintenanceOdometerKm, unit.Telemetry.LastLatitude, unit.Telemetry.LastLongitude,
            unit.Telemetry.LastPingAtUtc, unit.Telemetry.FuelEfficiencyKmPerLiter) : null;

        return new UnitDetailDto(
            unit.Id, unit.CompanyId, unit.EconomicNumber, unit.Vin, unit.Plate, unit.Brand, unit.ModelYear,
            unit.UnitType, unit.Status, specDto, insDto, sctDto, telDto, unit.CreatedAtUtc, unit.CreatedBy);
    }
}
