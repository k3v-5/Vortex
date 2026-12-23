using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.AutomatedReportsBi.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class AutomatedReportsBiService
{
    public async Task<Result<KpiMetricConceptLegacyDto>> GetKpiMetricConceptByIdLegacyAsync(
        int id,
        CancellationToken ct = default)
    {
        var companyId = _tenantContext.CurrentCompanyId;
        var item = await _dbContext.AnalyticsMetricDefinitions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (item == null)
            return Result<KpiMetricConceptLegacyDto>.Failure("No se encontró el concepto de métrica KPI.");

        return Result<KpiMetricConceptLegacyDto>.Success(new KpiMetricConceptLegacyDto(
            item.Id,
            item.CompanyId,
            item.Name,
            200,
            string.Empty));
    }

    public async Task<Result<KpiMetricConceptLegacyDto>> SaveKpiMetricConceptLegacyAsync(
        SaveKpiMetricConceptLegacyRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Concepto))
            return Result<KpiMetricConceptLegacyDto>.Success(new KpiMetricConceptLegacyDto(
                request.Id, _tenantContext.CurrentCompanyId, string.Empty, 400, "El campo Concepto es requerido"));

        var companyId = _tenantContext.CurrentCompanyId;
        var name = request.Concepto.Trim();
        var duplicate = await _dbContext.AnalyticsMetricDefinitions
            .AnyAsync(x => x.CompanyId == companyId && !x.IsDeleted && x.Id != request.Id && x.Name.ToUpper() == name.ToUpper(), ct);

        if (duplicate)
            return Result<KpiMetricConceptLegacyDto>.Success(new KpiMetricConceptLegacyDto(
                request.Id, companyId, name, 400, "Ya existe un concepto de métrica con el mismo nombre"));

        var performer = string.IsNullOrWhiteSpace(request.User) ? (_tenantContext.CurrentUser ?? "SYSTEM") : request.User.Trim();
        AnalyticsMetricDefinition entity;

        if (request.Id > 0)
        {
            var existing = await _dbContext.AnalyticsMetricDefinitions
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == companyId && !x.IsDeleted, ct);

            if (existing == null)
                return Result<KpiMetricConceptLegacyDto>.Failure("Ocurrió un error al realizar la acción, por favor, contacte al soporte. [ERR_SET_CON]");

            existing.Name = name;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            existing.UpdatedBy = performer;
            entity = existing;
        }
        else
        {
            var count = await _dbContext.AnalyticsMetricDefinitions.CountAsync(x => x.CompanyId == companyId, ct) + 1;
            entity = new AnalyticsMetricDefinition
            {
                CompanyId = companyId,
                MetricCode = $"KPI-{count:D4}",
                Name = name,
                BusinessCategory = "OPERACIONES",
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.AnalyticsMetricDefinitions.Add(entity);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<KpiMetricConceptLegacyDto>.Success(new KpiMetricConceptLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.Name,
            200,
            "Registro guardado correctamente"));
    }

    public async Task<Result<KpiMetricConceptLegacyDto>> DeleteKpiMetricConceptLegacyAsync(
        int id,
        string? user,
        CancellationToken ct = default)
    {
        var companyId = _tenantContext.CurrentCompanyId;
        var existing = await _dbContext.AnalyticsMetricDefinitions
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (existing == null)
            return Result<KpiMetricConceptLegacyDto>.Failure("Ocurrió un error al realizar la acción, por favor, contacte al soporte. [ERR_DEL_CON]");

        existing.IsDeleted = true;
        existing.DeletedAtUtc = DateTime.UtcNow;
        existing.DeletedBy = string.IsNullOrWhiteSpace(user) ? (_tenantContext.CurrentUser ?? "SYSTEM") : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<KpiMetricConceptLegacyDto>.Success(new KpiMetricConceptLegacyDto(
            id,
            companyId,
            existing.Name,
            200,
            "Registro eliminado correctamente"));
    }
}
