using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class FleetUnitSubTabsLegacyService : IFleetUnitSubTabsLegacyService
{
    private readonly VortexDbContext _context;

    public FleetUnitSubTabsLegacyService(VortexDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Result<UnitLegacyExtendedProfileDto>> GetUnitLegacyExtendedProfileAsync(
        int companyId,
        int unitId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<UnitLegacyExtendedProfileDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var unit = await _context.Units
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.CompanyId == companyId && u.Id == unitId, ct);
        if (unit is null)
            return Result<UnitLegacyExtendedProfileDto>.Failure("Unidad no encontrada.", "NOT_FOUND");

        var profile = await _context.UnitLegacyExtendedProfiles
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.UnitId == unitId && !p.IsDeleted, ct);

        return Result<UnitLegacyExtendedProfileDto>.Success(BuildExtendedProfileDto(unit, profile));
    }

    public async Task<Result<UnitLegacyExtendedProfileDto>> SaveUnitLegacyExtendedProfileAsync(
        SaveUnitLegacyExtendedProfileRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<UnitLegacyExtendedProfileDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var unit = await _context.Units
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Include(u => u.Specification)
            .FirstOrDefaultAsync(u => u.CompanyId == request.CompanyId && u.Id == request.UnitId && !u.IsDeleted, ct);
        if (unit is null)
            return Result<UnitLegacyExtendedProfileDto>.Failure("Unidad no encontrada.", "NOT_FOUND");

        bool requireOwner = request.EnforceOwnerOnTrailer || await IsCompanyRuleEnabledAsync(request.CompanyId, "VALIDA_PROPIETARIO_EN_REMOLQUE", ct);
        if (requireOwner && unit.UnitType.Equals("REMOLQUE", StringComparison.OrdinalIgnoreCase) && request.OwnerId.GetValueOrDefault() <= 0)
            return Result<UnitLegacyExtendedProfileDto>.Failure("No se puede guardar la unidad de tipo REMOLQUE sin asignar un propietario", "VALIDATION_ERROR");

        bool requireSct = request.EnforceSctConfig || await IsCompanyRuleEnabledAsync(request.CompanyId, "VALIDA_UNIDAD_CONFIGURACION_SCT", ct);
        var sctCfg = unit.Specification?.SctVehicleConfiguration;
        if (requireSct && !unit.UnitType.Equals("DOLLY", StringComparison.OrdinalIgnoreCase) && (string.IsNullOrWhiteSpace(sctCfg) || sctCfg == "0"))
            return Result<UnitLegacyExtendedProfileDto>.Failure("Especifique la configuración SCT", "VALIDATION_ERROR");

        bool requireCategory = request.EnforceUnitCategory || await IsCompanyRuleEnabledAsync(request.CompanyId, "VALIDA_CATEGORIA_UNIDAD", ct);
        if (requireCategory && (string.IsNullOrWhiteSpace(request.UnitCategory) || request.UnitCategory == "0"))
            return Result<UnitLegacyExtendedProfileDto>.Failure("El campo Categoria es requerido", "VALIDATION_ERROR");

        bool requireInciso = request.EnforceInsuranceInciso || await IsCompanyRuleEnabledAsync(request.CompanyId, "VALIDA_INCISO_FLOTA_VEHICULAR", ct);
        var subTypeUpper = (request.UnitSubType ?? string.Empty).Trim().ToUpperInvariant();
        if (requireInciso
            && (subTypeUpper.Contains("TRACTO") || subTypeUpper.Contains("TOLVA") || subTypeUpper.Contains("PIPA"))
            && string.IsNullOrWhiteSpace(request.InsuranceInciso))
        {
            return Result<UnitLegacyExtendedProfileDto>.Failure("Favor de capturar el Inciso del seguro.", "VALIDATION_ERROR");
        }

        if (request.OwnerId is > 0)
        {
            bool dupOwnerEco = await _context.UnitLegacyExtendedProfiles
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Join(_context.Units.AsNoTracking().IgnoreQueryFilters(),
                    p => p.UnitId,
                    u => u.Id,
                    (p, u) => new { p, u })
                .AnyAsync(x => x.p.CompanyId == request.CompanyId && !x.p.IsDeleted && !x.u.IsDeleted
                    && x.u.Id != unit.Id && x.u.EconomicNumber == unit.EconomicNumber
                    && x.p.OwnerId == request.OwnerId, ct);
            if (dupOwnerEco)
            {
                return Result<UnitLegacyExtendedProfileDto>.Failure(
                    $"El Numero Economico {unit.EconomicNumber} ya está registrado con el propietario {(string.IsNullOrWhiteSpace(request.OwnerName) ? request.OwnerId.ToString() : request.OwnerName)}.",
                    "CONFLICT");
            }
        }

        var actor = NormalizeActor(user);
        var now = DateTime.UtcNow;
        var profile = await _context.UnitLegacyExtendedProfiles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.UnitId == unit.Id && !p.IsDeleted, ct);

        if (profile is null)
        {
            profile = new UnitLegacyExtendedProfile
            {
                CompanyId = request.CompanyId,
                UnitId = unit.Id,
                PreviousOperationalStatus = unit.Status,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _context.UnitLegacyExtendedProfiles.Add(profile);
        }
        else
        {
            profile.UpdatedBy = actor;
            profile.UpdatedAtUtc = now;
        }

        profile.UnitSubType = request.UnitSubType?.Trim() ?? string.Empty;
        profile.UnitCategory = request.UnitCategory?.Trim() ?? string.Empty;
        profile.OwnerId = request.OwnerId is > 0 ? request.OwnerId : null;
        profile.OwnerName = request.OwnerName?.Trim() ?? string.Empty;
        profile.FuelType = request.FuelType?.Trim() ?? string.Empty;
        profile.LineOfBusinessId = request.LineOfBusinessId;
        profile.CostCenterId = request.CostCenterId;
        profile.BusinessSubLineId = request.BusinessSubLineId;
        profile.MeasurementDevice = request.MeasurementDevice?.Trim() ?? string.Empty;
        profile.ValeCategory = request.ValeCategory?.Trim() ?? string.Empty;
        profile.FuelYieldCategory = request.FuelYieldCategory?.Trim() ?? string.Empty;
        profile.InsuranceInciso = request.InsuranceInciso?.Trim() ?? string.Empty;
        profile.IsLeased = request.IsLeased;
        profile.LessorId = request.LessorId;
        profile.LeaseMonthsTotal = request.LeaseMonthsTotal;
        profile.LeaseCurrentInstallment = request.LeaseCurrentInstallment;
        profile.LeaseAmount = request.LeaseAmount;
        profile.LeaseCurrency = string.IsNullOrWhiteSpace(request.LeaseCurrency) ? "MXN" : request.LeaseCurrency.Trim().ToUpperInvariant();
        profile.MonthlyDepreciationPct = request.MonthlyDepreciationPct;
        profile.RemainingDepreciableAmount = request.RemainingDepreciableAmount;
        profile.DebitAccountId = request.DebitAccountId;
        profile.CreditAccountId = request.CreditAccountId;
        profile.OxxoGasCode = request.OxxoGasCode?.Trim() ?? string.Empty;
        profile.MontoroCode = request.MontoroCode?.Trim() ?? string.Empty;

        await _context.SaveChangesAsync(ct);
        return Result<UnitLegacyExtendedProfileDto>.Success(BuildExtendedProfileDto(unit, profile));
    }

    public async Task<Result<UnitLegacyExtendedProfileDto>> ToggleUnitWorkshopStatusAsync(
        ToggleUnitWorkshopStatusRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<UnitLegacyExtendedProfileDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var unit = await _context.Units
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.CompanyId == request.CompanyId && u.Id == request.UnitId && !u.IsDeleted, ct);
        if (unit is null)
            return Result<UnitLegacyExtendedProfileDto>.Failure("Unidad no encontrada.", "NOT_FOUND");
        if (unit.Status.Equals("BAJA", StringComparison.OrdinalIgnoreCase))
            return Result<UnitLegacyExtendedProfileDto>.Failure("No se puede cambiar estatus a taller en una unidad dada de baja.", "CONFLICT");

        var actor = NormalizeActor(user);
        var now = DateTime.UtcNow;
        var profile = await _context.UnitLegacyExtendedProfiles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.UnitId == unit.Id && !p.IsDeleted, ct);
        if (profile is null)
        {
            profile = new UnitLegacyExtendedProfile
            {
                CompanyId = unit.CompanyId,
                UnitId = unit.Id,
                PreviousOperationalStatus = unit.Status,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            _context.UnitLegacyExtendedProfiles.Add(profile);
        }

        if (request.EnterWorkshop)
        {
            if (!unit.Status.Equals("TALLER", StringComparison.OrdinalIgnoreCase))
                profile.PreviousOperationalStatus = unit.Status;
            unit.Status = "TALLER";
        }
        else
        {
            var restore = string.IsNullOrWhiteSpace(profile.PreviousOperationalStatus) || profile.PreviousOperationalStatus == "TALLER"
                ? "DISPONIBLE"
                : profile.PreviousOperationalStatus;
            unit.Status = restore;
        }

        unit.UpdatedBy = actor;
        unit.UpdatedAtUtc = now;
        profile.UpdatedBy = actor;
        profile.UpdatedAtUtc = now;
        await _context.SaveChangesAsync(ct);
        return Result<UnitLegacyExtendedProfileDto>.Success(BuildExtendedProfileDto(unit, profile));
    }

    public async Task<Result<UnitLegacyExtendedProfileDto>> ReactivateBajaUnitLegacyAsync(
        int companyId,
        int unitId,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<UnitLegacyExtendedProfileDto>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var unit = await _context.Units
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.CompanyId == companyId && u.Id == unitId, ct);
        if (unit is null)
            return Result<UnitLegacyExtendedProfileDto>.Failure("Unidad no encontrada.", "NOT_FOUND");

        if (!unit.IsDeleted && !unit.Status.Equals("BAJA", StringComparison.OrdinalIgnoreCase))
            return Result<UnitLegacyExtendedProfileDto>.Failure("La unidad no tiene estatus BAJA", "CONFLICT");

        var actor = NormalizeActor(user);
        unit.IsDeleted = false;
        unit.DeletedAtUtc = null;
        unit.DeletedBy = null;
        unit.Status = "DISPONIBLE";
        unit.UpdatedBy = actor;
        unit.UpdatedAtUtc = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);

        var profile = await _context.UnitLegacyExtendedProfiles
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.UnitId == unit.Id && !p.IsDeleted, ct);
        return Result<UnitLegacyExtendedProfileDto>.Success(BuildExtendedProfileDto(unit, profile));
    }

    private async Task<bool> IsCompanyRuleEnabledAsync(int companyId, string key, CancellationToken ct) =>
        await _context.CompanyParameterSettings
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(p => p.CompanyId == companyId && !p.IsDeleted
                && p.ParameterKey == key
                && (p.ParameterValue == "1" || p.ParameterValue.ToUpper() == "TRUE"), ct);

    private static UnitLegacyExtendedProfileDto BuildExtendedProfileDto(Unit u, UnitLegacyExtendedProfile? p) =>
        new(
            p?.Id ?? 0, u.CompanyId, u.Id, u.EconomicNumber, u.Vin, u.Plate, u.UnitType, u.Status,
            u.Status.Equals("TALLER", StringComparison.OrdinalIgnoreCase),
            p?.PreviousOperationalStatus ?? "DISPONIBLE",
            p?.UnitSubType ?? string.Empty, p?.UnitCategory ?? string.Empty,
            p?.OwnerId, p?.OwnerName ?? string.Empty, p?.FuelType ?? string.Empty,
            p?.LineOfBusinessId, p?.CostCenterId, p?.BusinessSubLineId,
            p?.MeasurementDevice ?? string.Empty, p?.ValeCategory ?? string.Empty,
            p?.FuelYieldCategory ?? string.Empty, p?.InsuranceInciso ?? string.Empty,
            p?.IsLeased ?? false, p?.LessorId, p?.LeaseMonthsTotal ?? 0, p?.LeaseCurrentInstallment ?? 0,
            p?.LeaseAmount ?? 0m, p?.LeaseCurrency ?? "MXN",
            p?.MonthlyDepreciationPct ?? 0m, p?.RemainingDepreciableAmount ?? 0m,
            p?.DebitAccountId, p?.CreditAccountId, p?.OxxoGasCode ?? string.Empty,
            p?.MontoroCode ?? string.Empty, p?.ExternalCopilotGpsId ?? string.Empty,
            p?.Status ?? "ACTIVO");

    private static string NormalizeActor(string? user) =>
        string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
}
