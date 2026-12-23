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

public partial class PayrollIncidentsService
{
    private const string HaceDevolucionesRuleCode = "HACE_DEVOLUCIONES";

    public async Task<Result<PayrollIncidentTypeRuleStatusDto>> GetIncidentTypeReturnRuleStatusLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollIncidentTypeRuleStatusDto>.Failure("Empresa requerida.");

        var enabled = await IsGeneratesReturnRuleEnabledAsync(companyId, ct);
        return Result<PayrollIncidentTypeRuleStatusDto>.Success(
            new PayrollIncidentTypeRuleStatusDto(companyId, enabled, HaceDevolucionesRuleCode));
    }

    public async Task<Result<IReadOnlyList<PayrollIncidentTypeLegacyDto>>> ListIncidentTypesLegacyAsync(
        int companyId,
        string? filtro = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<PayrollIncidentTypeLegacyDto>>.Failure("Empresa requerida.");

        var canConfigure = await IsGeneratesReturnRuleEnabledAsync(companyId, ct);

        var query = _context.PayrollIncidentTypes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.IsActive && x.Status != "ELIMINADO");

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            var term = filtro.Trim().ToLowerInvariant();
            query = query.Where(x => x.Name.ToLower().Contains(term) || x.Code.ToLower().Contains(term));
        }

        var items = await query
            .OrderBy(x => x.Name)
            .Select(x => new PayrollIncidentTypeLegacyDto(
                x.Id,
                x.CompanyId,
                x.Code,
                x.Name,
                x.GeneratesReturnToDepot,
                canConfigure,
                x.Status,
                string.Empty))
            .ToListAsync(ct);

        return Result<IReadOnlyList<PayrollIncidentTypeLegacyDto>>.Success(items);
    }

    public async Task<Result<PayrollIncidentTypeLegacyDto>> GetIncidentTypeByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollIncidentTypeLegacyDto>.Failure("Empresa requerida.");

        var entity = await _context.PayrollIncidentTypes
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.IsActive && x.Status != "ELIMINADO" && x.Id == id, ct);

        if (entity is null)
            return Result<PayrollIncidentTypeLegacyDto>.Failure("Tipo de incidencia no encontrado.", "NOT_FOUND");

        var canConfigure = await IsGeneratesReturnRuleEnabledAsync(companyId, ct);
        return Result<PayrollIncidentTypeLegacyDto>.Success(
            new PayrollIncidentTypeLegacyDto(entity.Id, entity.CompanyId, entity.Code, entity.Name, entity.GeneratesReturnToDepot, canConfigure, entity.Status, string.Empty));
    }

    public async Task<Result<PayrollIncidentTypeLegacyDto>> SaveIncidentTypeLegacyAsync(
        int companyId,
        SavePayrollIncidentTypeLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollIncidentTypeLegacyDto>.Failure("Empresa requerida.");
        if (string.IsNullOrWhiteSpace(request.Nombre))
            return Result<PayrollIncidentTypeLegacyDto>.Failure("Favor de capturar el Nombre.");

        var normalizedName = request.Nombre.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        var now = DateTime.UtcNow;

        var duplicate = await _context.PayrollIncidentTypes
            .IgnoreQueryFilters()
            .AnyAsync(
                x => !x.IsDeleted
                     && x.CompanyId == companyId
                     && x.IsActive
                     && x.Status != "ELIMINADO"
                     && x.Name.ToUpper() == normalizedName
                     && x.Id != request.Id,
                ct);

        if (duplicate)
            return Result<PayrollIncidentTypeLegacyDto>.Failure($"Ya existe un tipo de incidencia con nombre '{normalizedName}'.", "CONFLICT");

        var canConfigure = await IsGeneratesReturnRuleEnabledAsync(companyId, ct);
        var effectiveGeneratesReturn = canConfigure && request.GeneraRetorno;

        PayrollIncidentTypeRecord entity;
        if (request.Id > 0)
        {
            entity = await _context.PayrollIncidentTypes
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Status != "ELIMINADO" && x.Id == request.Id, ct)
                ?? null!;

            if (entity is null)
                return Result<PayrollIncidentTypeLegacyDto>.Failure("Tipo de incidencia no encontrado.", "NOT_FOUND");

            entity.Name = normalizedName;
            entity.GeneratesReturnToDepot = effectiveGeneratesReturn;
            if (!string.IsNullOrWhiteSpace(request.Description))
                entity.Description = request.Description.Trim();
            entity.Status = "ACTIVE";
            entity.IsActive = true;
            entity.UpdatedAtUtc = now;
            entity.UpdatedBy = actor;
        }
        else
        {
            var countAll = await _context.PayrollIncidentTypes.IgnoreQueryFilters().CountAsync(x => x.CompanyId == companyId, ct) + 1;
            var code = string.IsNullOrWhiteSpace(request.Code)
                ? $"INC-{countAll:0000}"
                : request.Code.Trim().ToUpperInvariant();

            while (await _context.PayrollIncidentTypes.IgnoreQueryFilters().AnyAsync(x => x.CompanyId == companyId && x.Code == code, ct))
            {
                countAll++;
                code = $"INC-{countAll:0000}";
            }

            entity = new PayrollIncidentTypeRecord
            {
                CompanyId = companyId,
                Code = code,
                Name = normalizedName,
                Category = "Absence",
                GeneratesReturnToDepot = effectiveGeneratesReturn,
                Description = request.Description?.Trim(),
                Status = "ACTIVE",
                IsActive = true,
                CreatedAtUtc = now,
                CreatedBy = actor
            };

            await _context.PayrollIncidentTypes.AddAsync(entity, ct);
        }

        await _context.SaveChangesAsync(ct);
        return Result<PayrollIncidentTypeLegacyDto>.Success(
            new PayrollIncidentTypeLegacyDto(entity.Id, entity.CompanyId, entity.Code, entity.Name, entity.GeneratesReturnToDepot, canConfigure, entity.Status, "Registro guardado correctamente"));
    }

    public async Task<Result<string>> DeleteIncidentTypeLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var entity = await _context.PayrollIncidentTypes
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Status != "ELIMINADO" && x.Id == id, ct);

        if (entity is null)
            return Result<string>.Failure("Tipo de incidencia no encontrado.", "NOT_FOUND");

        var isReferenced = await _context.AguinaldoIncidentImpactConfigs
            .IgnoreQueryFilters()
            .AnyAsync(a => !a.IsDeleted && a.CompanyId == companyId && a.IncidentTypeId == id, ct);

        if (isReferenced)
            return Result<string>.Failure("No se puede eliminar el tipo de incidencia porque está vinculado a configuraciones activas.", "CONFLICT");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim().ToUpperInvariant();
        entity.Status = "ELIMINADO";
        entity.IsActive = false;
        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Registro eliminado correctamente");
    }

    private async Task<bool> IsGeneratesReturnRuleEnabledAsync(int companyId, CancellationToken ct)
    {
        var workflowRule = await _context.WorkflowActiveValidationRules
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                r => !r.IsDeleted && r.CompanyId == companyId && r.ValidationRuleCode == HaceDevolucionesRuleCode,
                ct);

        if (workflowRule is not null)
            return workflowRule.IsActiveForCompany;

        var param = await _context.CompanyParameterSettings
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(
                p => !p.IsDeleted && p.CompanyId == companyId && p.ParameterKey == HaceDevolucionesRuleCode,
                ct);

        if (param is null || string.IsNullOrWhiteSpace(param.ParameterValue))
            return false;

        var val = param.ParameterValue.Trim().ToUpperInvariant();
        return val is "1" or "TRUE" or "SI" or "YES" or "ACTIVO";
    }
}
