using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class FleetUnitSpecialModesLegacyService : IFleetUnitSpecialModesLegacyService
{
    private readonly VortexDbContext _context;
    private readonly ILogger<FleetUnitSpecialModesLegacyService> _logger;
    private readonly IValidator<SaveUnitMasterProfileLegacyRequest> _masterValidator;
    private readonly IValidator<SaveUnitLandfillLegacyRequest> _landfillValidator;
    private readonly IValidator<SaveUnitCfdiStampingLegacyRequest> _cfdiValidator;
    private readonly IValidator<SaveUnitGeneralFuelEfficiencyRequest> _generalFuelValidator;

    public FleetUnitSpecialModesLegacyService(
        VortexDbContext context,
        ILogger<FleetUnitSpecialModesLegacyService> logger,
        IValidator<SaveUnitMasterProfileLegacyRequest> masterValidator,
        IValidator<SaveUnitLandfillLegacyRequest> landfillValidator,
        IValidator<SaveUnitCfdiStampingLegacyRequest> cfdiValidator,
        IValidator<SaveUnitGeneralFuelEfficiencyRequest> generalFuelValidator)
    {
        _context = context;
        _logger = logger;
        _masterValidator = masterValidator;
        _landfillValidator = landfillValidator;
        _cfdiValidator = cfdiValidator;
        _generalFuelValidator = generalFuelValidator;
    }

    private static DateTime? NormalizeUtc(DateTime? dt) =>
        dt.HasValue
            ? (dt.Value.Kind == DateTimeKind.Utc ? dt.Value : DateTime.SpecifyKind(dt.Value, DateTimeKind.Utc))
            : null;

    private static string ResolveActor(string? requestedUser, string? fallbackUser) =>
        !string.IsNullOrWhiteSpace(requestedUser)
            ? requestedUser.Trim()
            : (!string.IsNullOrWhiteSpace(fallbackUser) ? fallbackUser.Trim() : "SYSTEM");

    private async Task<string?> ValidateUniqueEconomicNumberAsync(
        int companyId,
        string normalizedEco,
        int excludeUnitId,
        CancellationToken ct)
    {
        var duplicate = await _context.Units
            .AsNoTracking()
            .Where(u => u.CompanyId == companyId && u.Id != excludeUnitId && u.EconomicNumber == normalizedEco)
            .Select(u => new { u.Id })
            .FirstOrDefaultAsync(ct);

        return duplicate is null
            ? null
            : $"El número económico '{normalizedEco}' ya existe registrado en la empresa (ID: {duplicate.Id}).";
    }

    private async Task<string?> ValidateSameVinLegacyAsync(
        int companyId,
        string? rawVin,
        int excludeUnitId,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(rawVin))
            return null;

        var normalizedVin = rawVin.Trim().ToUpperInvariant();
        var existing = await _context.Units
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(u => u.CompanyId == companyId && u.Id != excludeUnitId && u.Vin == normalizedVin)
            .Select(u => new { u.Id, u.EconomicNumber, u.IsDeleted })
            .FirstOrDefaultAsync(ct);

        if (existing is null)
            return null;

        return existing.IsDeleted
            ? $"Regla de Flota (stp_Unidades_ValidaMismoVIN_v1): La unidad ID {existing.Id} (Económico '{existing.EconomicNumber}') ya existe con este VIN y se encuentra dada de baja. Debe reactivarla."
            : $"Regla de Flota (stp_Unidades_ValidaMismoVIN_v1): Este VIN '{normalizedVin}' ya existe registrado en la unidad ID: {existing.Id}.";
    }

    private async Task<string?> ValidatePlateUniquenessAsync(
        string? rawPlate,
        int excludeUnitId,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(rawPlate))
            return null;

        var normalizedPlate = rawPlate.Trim().ToUpperInvariant();
        var existing = await _context.Units
            .AsNoTracking()
            .Where(u => u.Id != excludeUnitId && u.Plate == normalizedPlate)
            .Select(u => new { u.Id })
            .FirstOrDefaultAsync(ct);

        return existing is null
            ? null
            : $"Regla de Flota (stp_ValidaPlacaSerieUnidad): La placa '{normalizedPlate}' ya se encuentra registrada en otra unidad (ID: {existing.Id}).";
    }

    private async Task<string?> EnsureNoActiveTripsAsync(
        int companyId,
        string economicNumber,
        CancellationToken ct)
    {
        var hasActiveTrips = await _context.TripDispatchAuthorizations
            .AsNoTracking()
            .AnyAsync(d =>
                d.CompanyId == companyId &&
                !d.IsDeleted &&
                d.Status == TripDispatchStatus.DespachadoEnRuta &&
                (d.TractorUnitCode == economicNumber || d.Trailer1Code == economicNumber || d.Trailer2Code == economicNumber),
                ct);

        return hasActiveTrips
            ? $"Regla de Flota (stp_ValidaUnidadEnViajes): No se puede eliminar la unidad '{economicNumber}', tiene bitácoras de viaje activas en ruta."
            : null;
    }

    private async Task<Result<string>> SoftDeleteUnitCoreAsync(
        int companyId,
        int unitId,
        string user,
        string auditReason,
        CancellationToken ct)
    {
        if (companyId <= 0)
            return Result<string>.Failure("La empresa es obligatoria.", "VALIDATION_ERROR");

        var unit = await _context.Units
            .FirstOrDefaultAsync(u => u.Id == unitId && u.CompanyId == companyId && !u.IsDeleted, ct);
        if (unit is null)
            return Result<string>.Failure($"Unidad {unitId} no encontrada para la empresa {companyId}.", "NOT_FOUND");

        var tripConflict = await EnsureNoActiveTripsAsync(companyId, unit.EconomicNumber, ct);
        if (tripConflict is not null)
            return Result<string>.Failure(tripConflict, "CONFLICT");

        var now = DateTime.UtcNow;
        var actor = ResolveActor(user, "SYSTEM");
        unit.IsDeleted = true;
        unit.DeletedAtUtc = now;
        unit.DeletedBy = actor;
        unit.Status = "BAJA";
        unit.UpdatedAtUtc = now;
        unit.UpdatedBy = actor;

        var profile = await _context.UnitLandfillAndFuelProfiles
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.UnitId == unitId && !p.IsDeleted, ct);
        if (profile is not null)
        {
            profile.BajaType ??= "BAJA_DEFINITIVA";
            profile.BajaDateUtc ??= now;
            profile.LastBajaDateUtc = now;
            profile.BajaComment = string.IsNullOrWhiteSpace(profile.BajaComment) ? auditReason : profile.BajaComment;
            profile.Status = "BAJA";
            profile.IsDeleted = true;
            profile.DeletedAtUtc = now;
            profile.DeletedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        _logger.LogInformation("Unidad {UnitId} ({EconomicNumber}) dada de baja por {Actor} en empresa {CompanyId}.", unitId, unit.EconomicNumber, actor, companyId);
        return Result<string>.Success($"Unidad '{unit.EconomicNumber}' dada de baja correctamente.");
    }
}
