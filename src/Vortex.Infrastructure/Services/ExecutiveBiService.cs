using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class ExecutiveBiService : IExecutiveBiService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateKpiTargetRequest> _createTargetValidator;
    private readonly IValidator<ResolveControlTowerAlertRequest> _resolveAlertValidator;
    private readonly ILogger<ExecutiveBiService> _logger;

    public ExecutiveBiService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateKpiTargetRequest> createTargetValidator,
        IValidator<ResolveControlTowerAlertRequest> resolveAlertValidator,
        ILogger<ExecutiveBiService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _createTargetValidator = createTargetValidator ?? throw new ArgumentNullException(nameof(createTargetValidator));
        _resolveAlertValidator = resolveAlertValidator ?? throw new ArgumentNullException(nameof(resolveAlertValidator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<ExecutiveBiSummaryDto>> GetExecutiveSummaryAsync(int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IExecutiveBiPolicy>(companyId);
            var company = await _dbContext.Companies.FirstOrDefaultAsync(c => c.Id == companyId, cancellationToken);
            var companyName = company?.BusinessName ?? policy.DefaultCompanyName;
            var policyName = policy.PolicyDescription;

            var fleetRes = await GetFleetUtilizationAsync(companyId, cancellationToken);
            var fleet = fleetRes.IsSuccess ? fleetRes.Value! : new FleetUtilizationSummaryDto(0, 0, 0, 0, 0, 0);

            var now = DateTime.UtcNow;
            var finRes = await GetFinancialHealthAsync(companyId, now.Year, now.Month, cancellationToken);
            var finHealth = finRes.IsSuccess
                ? finRes.Value!
                : new ExecutiveFinancialHealthDto(0, companyId, now.Year, now.Month, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, "SIN_DATOS");

            var alerts = await _dbContext.ControlTowerAlerts
                .Where(a => a.CompanyId == companyId && !a.IsResolved)
                .OrderByDescending(a => a.Severity == "CRITICA" ? 3 : a.Severity == "ADVERTENCIA" ? 2 : 1)
                .ThenByDescending(a => a.TriggeredAtUtc)
                .Select(a => new ControlTowerAlertDto(
                    a.Id,
                    a.CompanyId,
                    a.AlertCode,
                    a.Title,
                    a.Description,
                    a.Category,
                    a.Severity,
                    a.RelatedEntity,
                    a.RelatedEntityId,
                    a.TriggeredAtUtc,
                    a.IsResolved,
                    a.ResolvedAtUtc,
                    a.ResolvedBy,
                    a.ResolutionNotes,
                    a.ActionTaken
                ))
                .ToListAsync(cancellationToken);

            var snapshots = await _dbContext.ExecutiveKpiSnapshots
                .Where(s => s.CompanyId == companyId && s.FiscalYear == now.Year && (s.FiscalMonth == now.Month || s.FiscalMonth == 0))
                .OrderBy(s => s.KpiCode)
                .Select(s => new ExecutiveKpiSnapshotDto(
                    s.Id,
                    s.CompanyId,
                    s.KpiCode,
                    s.KpiName,
                    s.Category,
                    s.SnapshotDateUtc,
                    s.FiscalYear,
                    s.FiscalMonth,
                    s.TargetValue,
                    s.ActualValue,
                    s.VarianceValue,
                    s.AchievementPercentage,
                    s.HealthStatus,
                    s.UnitOfMeasure,
                    s.TotalEvaluatedItems
                ))
                .ToListAsync(cancellationToken);

            var otdActual = snapshots.FirstOrDefault(s => s.KpiCode == "OTD_PCT")?.ActualValue ?? policy.BaselineOtdActual;
            var dieselActual = snapshots.FirstOrDefault(s => s.KpiCode == "DIESEL_KM_L")?.ActualValue ?? policy.BaselineDieselActual;
            var emptyKmActual = snapshots.FirstOrDefault(s => s.KpiCode == "EMPTY_KM_PCT")?.ActualValue ?? policy.BaselineEmptyKmActual;
            var grossMarginActual = snapshots.FirstOrDefault(s => s.KpiCode == "GROSS_MARGIN_PCT")?.ActualValue ?? policy.BaselineGrossMarginActual;

            var summary = new ExecutiveBiSummaryDto(
                companyId,
                companyName,
                policyName,
                policy.TargetOtdPercentage,
                otdActual,
                policy.TargetDieselEfficiencyKmPerLiter,
                dieselActual,
                policy.MaxEmptyKilometerPercentage,
                emptyKmActual,
                policy.MinimumGrossMarginPercentage,
                grossMarginActual,
                fleet,
                finHealth,
                snapshots,
                alerts
            );

            return Result<ExecutiveBiSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener el resumen ejecutivo de BI para la empresa {CompanyId}", companyId);
            return Result<ExecutiveBiSummaryDto>.Failure($"Error al generar resumen ejecutivo: {ex.Message}");
        }
    }

    public async Task<Result<List<ExecutiveKpiTargetDto>>> GetKpiTargetsAsync(int companyId, int? year = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.ExecutiveKpiTargets.Where(t => t.CompanyId == companyId);
            if (year.HasValue)
                query = query.Where(t => t.FiscalYear == year.Value);

            var targets = await query
                .OrderBy(t => t.Category)
                .ThenBy(t => t.KpiCode)
                .Select(t => new ExecutiveKpiTargetDto(
                    t.Id,
                    t.CompanyId,
                    t.KpiCode,
                    t.KpiName,
                    t.Category,
                    t.FiscalYear,
                    t.FiscalMonth,
                    t.TargetValue,
                    t.WarningThreshold,
                    t.CriticalThreshold,
                    t.UnitOfMeasure,
                    t.NaturalDays,
                    t.BusinessDays,
                    t.BaseLocationId,
                    t.Status,
                    t.Notes
                ))
                .ToListAsync(cancellationToken);

            return Result<List<ExecutiveKpiTargetDto>>.Success(targets);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar metas de KPI para empresa {CompanyId}", companyId);
            return Result<List<ExecutiveKpiTargetDto>>.Failure($"Error al consultar metas: {ex.Message}");
        }
    }

    public async Task<Result<ExecutiveKpiTargetDto>> CreateKpiTargetAsync(int companyId, CreateKpiTargetRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var valResult = await _createTargetValidator.ValidateAsync(request, cancellationToken);
            if (!valResult.IsValid)
            {
                var errors = string.Join("; ", valResult.Errors.Select(e => e.ErrorMessage));
                return Result<ExecutiveKpiTargetDto>.Failure(errors);
            }

            var target = new ExecutiveKpiTarget
            {
                CompanyId = companyId,
                KpiCode = request.KpiCode.Trim().ToUpperInvariant(),
                KpiName = request.KpiName.Trim(),
                Category = request.Category.Trim().ToUpperInvariant(),
                FiscalYear = request.FiscalYear,
                FiscalMonth = request.FiscalMonth,
                TargetValue = request.TargetValue,
                WarningThreshold = request.WarningThreshold,
                CriticalThreshold = request.CriticalThreshold,
                UnitOfMeasure = request.UnitOfMeasure.Trim(),
                NaturalDays = request.NaturalDays,
                BusinessDays = request.BusinessDays,
                BaseLocationId = request.BaseLocationId,
                Status = "ACTIVO",
                Notes = request.Notes ?? string.Empty
            };

            _dbContext.ExecutiveKpiTargets.Add(target);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new ExecutiveKpiTargetDto(
                target.Id,
                target.CompanyId,
                target.KpiCode,
                target.KpiName,
                target.Category,
                target.FiscalYear,
                target.FiscalMonth,
                target.TargetValue,
                target.WarningThreshold,
                target.CriticalThreshold,
                target.UnitOfMeasure,
                target.NaturalDays,
                target.BusinessDays,
                target.BaseLocationId,
                target.Status,
                target.Notes
            );

            return Result<ExecutiveKpiTargetDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear meta de KPI");
            return Result<ExecutiveKpiTargetDto>.Failure($"Error al registrar meta de KPI: {ex.Message}");
        }
    }
}
