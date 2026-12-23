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

public partial class PayrollCompensationService
{
    public async Task<Result<CalculatePerceptionTopResultDto>> CalculatePerceptionTopLegacyAsync(
        int companyId,
        decimal monto,
        string tipo,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CalculatePerceptionTopResultDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var normalizedType = (tipo ?? string.Empty).Trim().ToUpperInvariant();
        if (normalizedType is "PORCENTAJE" or "DIAS" or "SBC" or "PESOS" or "FIJO" or "")
        {
            return Result<CalculatePerceptionTopResultDto>.Success(
                new CalculatePerceptionTopResultDto(monto, normalizedType, 1m, monto));
        }

        var factor = normalizedType switch
        {
            "UMA" => await ResolveStatutoryDailyRateAsync(companyId, "UMA", ct),
            "SMG" => await ResolveStatutoryDailyRateAsync(companyId, "SMG", ct),
            _ => 1m
        };

        var calculated = Math.Round(monto * factor, 2, MidpointRounding.AwayFromZero);
        return Result<CalculatePerceptionTopResultDto>.Success(
            new CalculatePerceptionTopResultDto(monto, normalizedType, factor, calculated));
    }

    public async Task<Result<IReadOnlyList<PayrollGlobalPerceptionLegacyDto>>> ListGlobalPerceptionsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollGlobalPerceptionLegacyDto>>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var concepts = await _context.PayrollGlobalConceptDefinitionRecords
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && x.TipoConcepto == 2 && !x.IsDeleted)
            .OrderBy(x => x.CodigoNomina)
            .ToListAsync(ct);

        var conceptIds = concepts.Select(c => c.Id).ToList();
        var configs = conceptIds.Count == 0
            ? new Dictionary<int, PayrollGlobalPerceptionConfigRecord>()
            : await _context.PayrollGlobalPerceptionConfigRecords
                .AsNoTracking()
                .Where(c => c.CompanyId == companyId && !c.IsDeleted && conceptIds.Contains(c.GlobalConceptId))
                .ToDictionaryAsync(c => c.GlobalConceptId, ct);

        var list = concepts
            .Select(c => MapGlobalPerceptionDto(c, configs.GetValueOrDefault(c.Id), "OK"))
            .ToList();

        return Result<IReadOnlyList<PayrollGlobalPerceptionLegacyDto>>.Success(list);
    }

    public async Task<Result<PayrollGlobalPerceptionLegacyDto>> GetGlobalPerceptionByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollGlobalPerceptionLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var concept = await _context.PayrollGlobalConceptDefinitionRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && x.TipoConcepto == 2 && !x.IsDeleted, ct);

        if (concept == null)
            return Result<PayrollGlobalPerceptionLegacyDto>.Failure("Percepción global no encontrada.", "NOT_FOUND");

        var config = await _context.PayrollGlobalPerceptionConfigRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.GlobalConceptId == concept.Id && c.CompanyId == companyId && !c.IsDeleted, ct);

        return Result<PayrollGlobalPerceptionLegacyDto>.Success(MapGlobalPerceptionDto(concept, config, "OK"));
    }

    public async Task<Result<PayrollGlobalPerceptionLegacyDto>> SaveGlobalPerceptionLegacyAsync(
        SavePayrollGlobalPerceptionLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<PayrollGlobalPerceptionLegacyDto>.Failure("Empresa requerida.", "INVALID_COMPANY");

        if (string.IsNullOrWhiteSpace(request.CodigoNomina) || string.IsNullOrWhiteSpace(request.Concepto))
            return Result<PayrollGlobalPerceptionLegacyDto>.Failure("Código y concepto de percepción global son requeridos.", "VALIDATION_ERROR");

        var satCode = request.CodigoSat?.Trim() ?? string.Empty;
        if (request.EsFiscal
            && string.Equals(satCode, "038", StringComparison.Ordinal)
            && (request.Tope > 0m || request.Excento > 0m))
        {
            return Result<PayrollGlobalPerceptionLegacyDto>.Failure(
                "La clave SAT 038 (Vales de despensa) no puede tener montos en Tope ni Exento. Por favor, configure estos campos en 0.",
                "SAT_038_ZERO_CAP_EXEMPT_REQUIRED");
        }

        var code = request.CodigoNomina.Trim();
        bool duplicate = await _context.PayrollGlobalConceptDefinitionRecords
            .AsNoTracking()
            .AnyAsync(x => x.CompanyId == request.CompanyId
                           && x.TipoConcepto == 2
                           && !x.IsDeleted
                           && x.Id != request.Id
                           && x.CodigoNomina.ToUpper() == code.ToUpper(), ct);

        if (duplicate)
            return Result<PayrollGlobalPerceptionLegacyDto>.Failure("Ya existe una percepción global con el código especificado.", "DUPLICATE_CODE");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        PayrollGlobalConceptDefinitionRecord concept;

        if (request.Id > 0)
        {
            var existing = await _context.PayrollGlobalConceptDefinitionRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && x.TipoConcepto == 2 && !x.IsDeleted, ct);

            if (existing == null)
                return Result<PayrollGlobalPerceptionLegacyDto>.Failure("Percepción global no encontrada.", "NOT_FOUND");

            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = actor;
            concept = existing;
        }
        else
        {
            concept = new PayrollGlobalConceptDefinitionRecord
            {
                CompanyId = request.CompanyId,
                TipoConcepto = 2,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _context.PayrollGlobalConceptDefinitionRecords.AddAsync(concept, ct);
        }

        concept.CodigoNomina = code;
        concept.Concepto = request.Concepto.Trim();
        concept.CuentaContable = request.CuentaContable?.Trim();
        concept.IdCuenta = request.IdCuenta;
        concept.EsFiscal = request.EsFiscal;
        concept.CodigoSat = request.EsFiscal ? satCode : null;
        concept.IdCodigoSat = request.EsFiscal ? request.IdCodigoSat : 0;
        concept.Estatus = string.IsNullOrWhiteSpace(request.Estatus) ? "ACTIVO" : request.Estatus.Trim();
        concept.ManipularEnRecibo = request.ManipularEnRecibo;
        concept.ConceptoDefault = request.ConceptoDefault;
        concept.Observaciones = request.Observaciones?.Trim();

        await _context.SaveChangesAsync(ct);

        var config = await _context.PayrollGlobalPerceptionConfigRecords
            .FirstOrDefaultAsync(c => c.GlobalConceptId == concept.Id && c.CompanyId == request.CompanyId && !c.IsDeleted, ct);

        if (config == null)
        {
            config = new PayrollGlobalPerceptionConfigRecord
            {
                GlobalConceptId = concept.Id,
                CompanyId = request.CompanyId,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            await _context.PayrollGlobalPerceptionConfigRecords.AddAsync(config, ct);
        }
        else
        {
            config.UpdatedAtUtc = DateTime.UtcNow;
            config.UpdatedBy = actor;
        }

        config.Tope = request.Tope;
        config.TipoTope = string.IsNullOrWhiteSpace(request.TipoTope) ? "UMA" : request.TipoTope.Trim().ToUpperInvariant();
        config.Excento = request.Excento;
        config.TipoExcento = string.IsNullOrWhiteSpace(request.TipoExcento) ? "UMA" : request.TipoExcento.Trim().ToUpperInvariant();
        config.PrevisionSocial = request.PrevisionSocial;
        config.NoIntegraVariabilidad = request.NoIntegraVariabilidad;
        config.IntegraCompletoVariabilidad = request.IntegraCompletoVariabilidad;
        config.EsBonoFijo = request.EsBonoFijo;
        config.ImporteFijo = request.EsBonoFijo ? request.ImporteFijo : 0m;
        config.EsOtrosPagos = request.EsOtrosPagos;
        config.NoIntegraISN = request.NoIntegraISN;
        config.IntegraCompletoISN = request.IntegraCompletoISN;

        await _context.SaveChangesAsync(ct);
        return Result<PayrollGlobalPerceptionLegacyDto>.Success(MapGlobalPerceptionDto(concept, config, "Se ha guardado el registro."));
    }

    public async Task<Result<string>> DeleteGlobalPerceptionLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.", "INVALID_COMPANY");

        var concept = await _context.PayrollGlobalConceptDefinitionRecords
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && x.TipoConcepto == 2 && !x.IsDeleted, ct);

        if (concept == null)
            return Result<string>.Failure("Percepción global no encontrada.", "NOT_FOUND");

        if (concept.ConceptoDefault)
            return Result<string>.Failure("No se puede eliminar un concepto default del sistema.", "DEFAULT_CONCEPT_LOCKED");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        concept.IsDeleted = true;
        concept.DeletedAtUtc = now;
        concept.DeletedBy = actor;

        var config = await _context.PayrollGlobalPerceptionConfigRecords
            .FirstOrDefaultAsync(c => c.GlobalConceptId == concept.Id && c.CompanyId == companyId && !c.IsDeleted, ct);
        if (config != null)
        {
            config.IsDeleted = true;
            config.DeletedAtUtc = now;
            config.DeletedBy = actor;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Se ha eliminado el registro.");
    }

    private Task<decimal> ResolveStatutoryDailyRateAsync(
        int companyId,
        string normalizedType,
        CancellationToken ct)
    {
        return normalizedType == "SMG"
            ? StatutoryReferenceResolver.ResolveMinimumWageGeneralAsync(_context, companyId, ct: ct)
            : StatutoryReferenceResolver.ResolveStatutoryDailyRateAsync(_context, companyId, normalizedType, ct: ct);
    }

    private static PayrollGlobalPerceptionLegacyDto MapGlobalPerceptionDto(
        PayrollGlobalConceptDefinitionRecord concept,
        PayrollGlobalPerceptionConfigRecord? config,
        string message) =>
        new(
            concept.Id,
            concept.CompanyId,
            concept.CodigoNomina,
            concept.Concepto,
            concept.CuentaContable,
            concept.IdCuenta,
            concept.EsFiscal,
            concept.CodigoSat,
            concept.IdCodigoSat,
            concept.Estatus,
            concept.ManipularEnRecibo,
            concept.ConceptoDefault,
            concept.Observaciones,
            config?.Tope ?? 0m,
            config?.TipoTope ?? "UMA",
            config?.Excento ?? 0m,
            config?.TipoExcento ?? "UMA",
            config?.PrevisionSocial ?? false,
            config?.NoIntegraVariabilidad ?? false,
            config?.IntegraCompletoVariabilidad ?? false,
            config?.EsBonoFijo ?? false,
            config?.ImporteFijo ?? 0m,
            config?.EsOtrosPagos ?? false,
            config?.NoIntegraISN ?? false,
            config?.IntegraCompletoISN ?? false,
            message);
}
