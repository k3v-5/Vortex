using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class DriverShiftAndAvailabilityService
{
    public async Task<Result<IReadOnlyList<DriverAbsenceTypeLegacyDto>>> GetAbsenceTypesLegacyAsync(
        int companyId,
        string? filter = null,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var query = _dbContext.DriverAbsenceTypeCatalogItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(t => t.CompanyId == cid && !t.IsDeleted && t.Status == "ACTIVO");

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLowerInvariant();
            query = query.Where(t => t.Code.ToLower().Contains(term) || t.Name.ToLower().Contains(term));
        }

        var items = await query.OrderBy(t => t.Code).ThenBy(t => t.Name).ToListAsync(ct);
        return Result<IReadOnlyList<DriverAbsenceTypeLegacyDto>>.Success(
            items.Select(i => MapAbsenceTypeDto(i, string.Empty)).ToList());
    }

    public async Task<Result<DriverAbsenceTypeLegacyDto>> GetAbsenceTypeLegacyByIdAsync(
        int id,
        int companyId,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var entity = await _dbContext.DriverAbsenceTypeCatalogItems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == cid && !t.IsDeleted, ct);

        if (entity is null)
            return Result<DriverAbsenceTypeLegacyDto>.Failure("No se pudo obtener la información, por favor contacte a soporte o intentelo de nuevo.");

        return Result<DriverAbsenceTypeLegacyDto>.Success(MapAbsenceTypeDto(entity, string.Empty));
    }

    public async Task<Result<DriverAbsenceTypeLegacyDto>> SaveAbsenceTypeLegacyAsync(
        SaveDriverAbsenceTypeLegacyRequest request,
        CancellationToken ct = default)
    {
        var code = (request.Code ?? string.Empty).Trim();
        var name = (request.Name ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            return Result<DriverAbsenceTypeLegacyDto>.Failure("No se pudo guardar el registro, por favor contacte a soporte.");

        if (code.Length > 20 || name.Length > 50)
            return Result<DriverAbsenceTypeLegacyDto>.Failure("No se pudo guardar el registro, por favor contacte a soporte.");

        if (!TryNormalizeDiscountMode(
                request.DiscountMode,
                request.PaidDayPercentage,
                request.FixedAmountMxn,
                out var mode,
                out var normalizedPct,
                out var normalizedAmount))
        {
            return Result<DriverAbsenceTypeLegacyDto>.Failure("No se pudo guardar el registro, por favor contacte a soporte.");
        }

        var cid = request.CompanyId > 0 ? request.CompanyId : 1;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        DriverAbsenceTypeCatalogItem? entity = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            entity = await _dbContext.DriverAbsenceTypeCatalogItems
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(t => t.Id == request.Id.Value && t.CompanyId == cid && !t.IsDeleted, ct);
            if (entity is null)
                return Result<DriverAbsenceTypeLegacyDto>.Failure("No se pudo guardar el registro, por favor contacte a soporte.");
        }

        if (entity is null)
        {
            entity = new DriverAbsenceTypeCatalogItem
            {
                CompanyId = cid,
                Status = "ACTIVO",
                CreatedAtUtc = now,
                CreatedBy = actor
            };
            _dbContext.DriverAbsenceTypeCatalogItems.Add(entity);
        }
        else
        {
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }

        entity.Code = code;
        entity.Name = name;
        entity.Description = (request.Description ?? string.Empty).Trim();
        if (entity.Description.Length > 200)
            entity.Description = entity.Description[..200];
        entity.DisabilityKind = (request.DisabilityKind ?? string.Empty).Trim();
        entity.DiscountMode = mode;
        entity.PaidDayPercentage = normalizedPct;
        entity.FixedAmountMxn = normalizedAmount;
        entity.AppliesToAdministrative = request.AppliesToAdministrative;
        entity.AppliesToOperational = request.AppliesToOperational;
        entity.AllowOverlap = request.AllowOverlap;

        await _dbContext.SaveChangesAsync(ct);
        return Result<DriverAbsenceTypeLegacyDto>.Success(MapAbsenceTypeDto(entity, "Se ha guardado el registro."));
    }

    public async Task<Result<string>> DeleteAbsenceTypeLegacyAsync(
        int id,
        int companyId,
        string? user,
        CancellationToken ct = default)
    {
        var cid = companyId > 0 ? companyId : 1;
        var entity = await _dbContext.DriverAbsenceTypeCatalogItems
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == cid && !t.IsDeleted, ct);

        if (entity is null)
            return Result<string>.Failure("No se pudo eliminar el Concepto, por favor contacte a soporte");

        entity.IsDeleted = true;
        entity.Status = "INACTIVO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success("Concepto de ausencia eliminado correctamente.");
    }

    private static bool TryNormalizeDiscountMode(
        string? requestedMode,
        int paidDayPercentage,
        decimal fixedAmountMxn,
        out string mode,
        out int pct,
        out decimal amount)
    {
        mode = (requestedMode ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(mode))
        {
            mode = fixedAmountMxn > 0m
                ? "MONTO"
                : paidDayPercentage >= 100
                    ? "DESCUENTO"
                    : paidDayPercentage <= 0
                        ? "SIN_DESCUENTO"
                        : "PORCENTAJE";
        }

        pct = 0;
        amount = 0m;
        switch (mode)
        {
            case "DESCUENTO":
                pct = 100;
                return true;
            case "SIN_DESCUENTO":
                pct = 0;
                return true;
            case "PORCENTAJE":
                if (paidDayPercentage <= 0 || paidDayPercentage >= 100)
                    return false;
                pct = paidDayPercentage;
                return true;
            case "MONTO":
                if (fixedAmountMxn <= 0m)
                    return false;
                amount = Math.Round(fixedAmountMxn, 2, MidpointRounding.AwayFromZero);
                return true;
            default:
                return false;
        }
    }

    private static DriverAbsenceTypeLegacyDto MapAbsenceTypeDto(
        DriverAbsenceTypeCatalogItem t,
        string message) =>
        new(
            t.Id,
            t.CompanyId,
            t.Code,
            t.Name,
            t.Description,
            t.DisabilityKind,
            t.DiscountMode,
            t.PaidDayPercentage,
            t.FixedAmountMxn,
            t.AppliesToAdministrative,
            t.AppliesToOperational,
            t.AllowOverlap,
            t.Status,
            message);
}
