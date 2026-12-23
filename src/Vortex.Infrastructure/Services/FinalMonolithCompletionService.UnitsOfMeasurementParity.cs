using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FinalMonolithCompletion.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FinalMonolithCompletionService
{
    public async Task<Result<UnitOfMeasurementSatLegacyDto>> GetSatUnitOfMeasurementByIdAsync(
        int id,
        CancellationToken ct = default)
    {
        var item = await _db.UnitOfMeasurementSats
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == _tenantContext.CurrentCompanyId && !x.IsDeleted, ct);

        if (item == null)
            return Result<UnitOfMeasurementSatLegacyDto>.Failure("Registro no encontrado.");

        return Result<UnitOfMeasurementSatLegacyDto>.Success(new UnitOfMeasurementSatLegacyDto(
            item.Id,
            item.CompanyId,
            item.SatCode,
            item.UnitName,
            item.Symbol,
            item.Description,
            item.EffectiveStartDateUtc,
            item.EffectiveEndDateUtc,
            string.Empty
        ));
    }

    public async Task<Result<UnitOfMeasurementSatLegacyDto>> SaveSatUnitOfMeasurementAsync(
        SaveUnitOfMeasurementSatRequest request,
        CancellationToken ct = default)
    {
        var companyId = _tenantContext.CurrentCompanyId;
        var performer = string.IsNullOrWhiteSpace(request.User) ? (_tenantContext.CurrentUser ?? "SYSTEM") : request.User.Trim();

        UnitOfMeasurementSat entity;
        if (request.Id > 0)
        {
            var existing = await _db.UnitOfMeasurementSats
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (existing == null)
                return Result<UnitOfMeasurementSatLegacyDto>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

            existing.SatCode = request.Clave?.Trim() ?? string.Empty;
            existing.UnitName = request.Nombre?.Trim() ?? string.Empty;
            existing.Symbol = request.NombreCorto?.Trim() ?? string.Empty;
            existing.Description = request.Descripcion?.Trim() ?? string.Empty;
            existing.EffectiveStartDateUtc = request.FechaInicioDeVigencia;
            existing.EffectiveEndDateUtc = request.FechaFinDeVigencia;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            entity = new UnitOfMeasurementSat
            {
                CompanyId = companyId,
                SatCode = request.Clave?.Trim() ?? string.Empty,
                UnitName = request.Nombre?.Trim() ?? string.Empty,
                Symbol = request.NombreCorto?.Trim() ?? string.Empty,
                Description = request.Descripcion?.Trim() ?? string.Empty,
                EffectiveStartDateUtc = request.FechaInicioDeVigencia,
                EffectiveEndDateUtc = request.FechaFinDeVigencia,
                IsActiveForCartaPorte = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _db.UnitOfMeasurementSats.Add(entity);
        }

        await _db.SaveChangesAsync(ct);
        return Result<UnitOfMeasurementSatLegacyDto>.Success(new UnitOfMeasurementSatLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.SatCode,
            entity.UnitName,
            entity.Symbol,
            entity.Description,
            entity.EffectiveStartDateUtc,
            entity.EffectiveEndDateUtc,
            $"El registro <b>{entity.Id}</b> fue guardado!."
        ));
    }

    public async Task<Result<string>> DeleteSatUnitOfMeasurementAsync(
        int id,
        string? user,
        CancellationToken ct = default)
    {
        if (id <= 0)
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        var companyId = _tenantContext.CurrentCompanyId;
        var performer = string.IsNullOrWhiteSpace(user) ? (_tenantContext.CurrentUser ?? "SYSTEM") : user.Trim();

        var existing = await _db.UnitOfMeasurementSats
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (existing == null)
            return Result<string>.Failure("El registro no fue actualizado! intente mas tarde o llame a soporte por favor.");

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = performer;

        await _db.SaveChangesAsync(ct);
        return Result<string>.Success($"El registro <b>{id}</b> fue Eliminado!.");
    }

    public async Task<Result<int>> GenerateDefaultSatUnitsAsync(CancellationToken ct = default)
    {
        var companyId = _tenantContext.CurrentCompanyId;
        var hasAny = await _db.UnitOfMeasurementSats
            .AnyAsync(x => x.CompanyId == companyId && !x.IsDeleted, ct);

        if (hasAny)
            return Result<int>.Success(0);

        var performer = _tenantContext.CurrentUser ?? "SYSTEM";
        var defaults = new List<UnitOfMeasurementSat>
        {
            new() { CompanyId = companyId, SatCode = "E48", UnitName = "Unidad de servicio", Symbol = "SRV", Description = "Unidad de medida SAT estándar para fletes", IsActiveForCartaPorte = true, CreatedBy = performer },
            new() { CompanyId = companyId, SatCode = "H87", UnitName = "Pieza", Symbol = "PZA", Description = "Unidad estándar de conteo", IsActiveForCartaPorte = true, CreatedBy = performer },
            new() { CompanyId = companyId, SatCode = "KGM", UnitName = "Kilogramo", Symbol = "KG", Description = "Unidad de masa para Carta Porte", IsActiveForCartaPorte = true, CreatedBy = performer },
            new() { CompanyId = companyId, SatCode = "TNE", UnitName = "Tonelada métrica", Symbol = "TON", Description = "Unidad de carga pesada", IsActiveForCartaPorte = true, CreatedBy = performer },
            new() { CompanyId = companyId, SatCode = "LTR", UnitName = "Litro", Symbol = "L", Description = "Unidad de volumen para líquidos/diésel", IsActiveForCartaPorte = true, CreatedBy = performer }
        };

        _db.UnitOfMeasurementSats.AddRange(defaults);
        await _db.SaveChangesAsync(ct);
        return Result<int>.Success(defaults.Count);
    }
}
