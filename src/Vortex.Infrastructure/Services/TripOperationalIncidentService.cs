using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class TripOperationalIncidentService : ITripOperationalIncidentService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ILogger<TripOperationalIncidentService> _logger;

    public TripOperationalIncidentService(
        VortexDbContext dbContext,
        ITenantContext tenantContext,
        ITenantPolicyProvider policyProvider,
        ILogger<TripOperationalIncidentService> logger)
    {
        _dbContext = dbContext;
        _tenantContext = tenantContext;
        _policyProvider = policyProvider;
        _logger = logger;
    }

    private int GetEffectiveCompanyId() =>
        _tenantContext.CurrentCompanyId > 0 ? _tenantContext.CurrentCompanyId : 1;

    public async Task<Result<TripIncidentsDashboardSummaryDto>> GetDashboardSummaryAsync(CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();

        var total = await _dbContext.TripOperationalIncidents
            .CountAsync(x => x.CompanyId == companyId && !x.IsDeleted, ct);

        var open = await _dbContext.TripOperationalIncidents
            .CountAsync(x => x.CompanyId == companyId && !x.IsResolved && x.Status != "CANCELADA" && !x.IsDeleted, ct);

        var critical = await _dbContext.TripOperationalIncidents
            .CountAsync(x => x.CompanyId == companyId && x.SeverityLevel == "CRITICA" && !x.IsDeleted, ct);

        var high = await _dbContext.TripOperationalIncidents
            .CountAsync(x => x.CompanyId == companyId && x.SeverityLevel == "ALTA" && !x.IsDeleted, ct);

        var avgDelay = total > 0
            ? (int)await _dbContext.TripOperationalIncidents
                .Where(x => x.CompanyId == companyId && !x.IsDeleted)
                .AverageAsync(x => (double)x.EstimatedDelayMinutes, ct)
            : 0;

        var pendingAck = await _dbContext.CustomerIncidentNotifications
            .CountAsync(x => x.CompanyId == companyId && x.ClientAcknowledgmentStatus == "PENDIENTE_ACUSE" && !x.IsDeleted, ct);

        var totalCost = await _dbContext.TripOperationalIncidents
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .SumAsync(x => x.EstimatedEconomicCost, ct);

        var resolved = await _dbContext.TripOperationalIncidents
            .CountAsync(x => x.CompanyId == companyId && x.IsResolved && !x.IsDeleted, ct);

        var summary = new TripIncidentsDashboardSummaryDto(
            total,
            open,
            critical,
            high,
            avgDelay,
            pendingAck,
            totalCost,
            resolved
        );

        return Result<TripIncidentsDashboardSummaryDto>.Success(summary);
    }

    public async Task<Result<IReadOnlyList<TripOperationalIncidentDto>>> GetIncidentsAsync(
        string? status = null,
        string? severity = null,
        int? customerId = null,
        CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var query = _dbContext.TripOperationalIncidents
            .Where(x => x.CompanyId == companyId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status) && status != "TODOS")
            query = query.Where(x => x.Status == status);

        if (!string.IsNullOrWhiteSpace(severity) && severity != "TODAS")
            query = query.Where(x => x.SeverityLevel == severity);

        if (customerId.HasValue && customerId.Value > 0)
            query = query.Where(x => x.CustomerId == customerId.Value);

        var items = await query
            .OrderByDescending(x => x.IncidentDateUtc)
            .Select(x => new TripOperationalIncidentDto(
                x.Id,
                x.CompanyId,
                x.IncidentFolio,
                x.AssignmentOrderId,
                x.AssignmentOrderFolio,
                x.UnitId,
                x.UnitEconomicNumber,
                x.TrailerId,
                x.TrailerEconomicNumber,
                x.OperatorId,
                x.OperatorFullName,
                x.CustomerId,
                x.CustomerName,
                x.IncidentDateUtc,
                x.ReportedDateUtc,
                x.IncidentLocation,
                x.Latitude,
                x.Longitude,
                x.IncidentTypeId,
                x.IncidentTypeCode,
                x.SeverityLevel,
                x.EstimatedDelayMinutes,
                x.EstimatedEconomicCost,
                x.Description,
                x.ImmediateActionTaken,
                x.Status,
                x.IsResolved,
                x.ResolvedDateUtc,
                x.ResolutionSummary,
                x.RootCauseCategory,
                x.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripOperationalIncidentDto>>.Success(items);
    }

    public async Task<Result<TripOperationalIncidentDto>> GetIncidentByIdAsync(int id, CancellationToken ct = default)
    {
        var companyId = GetEffectiveCompanyId();
        var x = await _dbContext.TripOperationalIncidents
            .FirstOrDefaultAsync(i => i.Id == id && i.CompanyId == companyId && !i.IsDeleted, ct);

        if (x == null)
            return Result<TripOperationalIncidentDto>.Failure($"Incidencia operativa con ID {id} no encontrada.");

        var dto = new TripOperationalIncidentDto(
            x.Id,
            x.CompanyId,
            x.IncidentFolio,
            x.AssignmentOrderId,
            x.AssignmentOrderFolio,
            x.UnitId,
            x.UnitEconomicNumber,
            x.TrailerId,
            x.TrailerEconomicNumber,
            x.OperatorId,
            x.OperatorFullName,
            x.CustomerId,
            x.CustomerName,
            x.IncidentDateUtc,
            x.ReportedDateUtc,
            x.IncidentLocation,
            x.Latitude,
            x.Longitude,
            x.IncidentTypeId,
            x.IncidentTypeCode,
            x.SeverityLevel,
            x.EstimatedDelayMinutes,
            x.EstimatedEconomicCost,
            x.Description,
            x.ImmediateActionTaken,
            x.Status,
            x.IsResolved,
            x.ResolvedDateUtc,
            x.ResolutionSummary,
            x.RootCauseCategory,
            x.CreatedAtUtc
        );

        return Result<TripOperationalIncidentDto>.Success(dto);
    }

    public async Task<Result<TripOperationalIncidentDto>> CreateIncidentAsync(CreateTripOperationalIncidentDto dto, CancellationToken ct = default)
    {
        var validator = new CreateTripOperationalIncidentValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<TripOperationalIncidentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = GetEffectiveCompanyId();
        var policy = _policyProvider.GetPolicy<ITripOperationalIncidentPolicy>(companyId);

        var (assessedSeverity, requiresEscalation, requiresCustomerNotice) = policy.AssessIncidentSeverity(
            dto.IncidentTypeCode,
            dto.EstimatedDelayMinutes,
            dto.EstimatedEconomicCost
        );

        var year = DateTime.UtcNow.Year;
        var nextCount = await _dbContext.TripOperationalIncidents.CountAsync(x => x.CompanyId == companyId, ct) + 1;
        var folio = $"INC-{year}-{nextCount:D4}";

        var incident = new TripOperationalIncident
        {
            CompanyId = companyId,
            IncidentFolio = folio,
            AssignmentOrderId = dto.AssignmentOrderId,
            AssignmentOrderFolio = dto.AssignmentOrderFolio,
            UnitId = dto.UnitId,
            UnitEconomicNumber = dto.UnitEconomicNumber,
            TrailerId = dto.TrailerId,
            TrailerEconomicNumber = dto.TrailerEconomicNumber,
            OperatorId = dto.OperatorId,
            OperatorFullName = dto.OperatorFullName,
            CustomerId = dto.CustomerId,
            CustomerName = dto.CustomerName,
            IncidentDateUtc = dto.IncidentDateUtc,
            ReportedDateUtc = DateTime.UtcNow,
            IncidentLocation = dto.IncidentLocation,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            IncidentTypeId = dto.IncidentTypeId,
            IncidentTypeCode = dto.IncidentTypeCode,
            SeverityLevel = assessedSeverity,
            EstimatedDelayMinutes = dto.EstimatedDelayMinutes,
            EstimatedEconomicCost = dto.EstimatedEconomicCost,
            Description = dto.Description,
            ImmediateActionTaken = dto.ImmediateActionTaken,
            Status = "ABIERTA",
            IsResolved = false,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.TripOperationalIncidents.Add(incident);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Incidencia operativa {Folio} registrada con severidad {Severity} para orden {OrderFolio}.",
            folio, assessedSeverity, dto.AssignmentOrderFolio);

        return await GetIncidentByIdAsync(incident.Id, ct);
    }

    public async Task<Result<TripOperationalIncidentDto>> UpdateIncidentStatusAsync(UpdateTripOperationalIncidentStatusDto dto, CancellationToken ct = default)
    {
        var validator = new UpdateTripOperationalIncidentStatusValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<TripOperationalIncidentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = GetEffectiveCompanyId();
        var incident = await _dbContext.TripOperationalIncidents
            .FirstOrDefaultAsync(x => x.Id == dto.IncidentId && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (incident == null)
            return Result<TripOperationalIncidentDto>.Failure($"Incidencia operativa #{dto.IncidentId} no encontrada.");

        incident.Status = dto.NewStatus;
        incident.UpdatedAtUtc = DateTime.UtcNow;
        incident.UpdatedBy = _tenantContext.CurrentUser;

        if (dto.NewStatus == "RESUELTA" || dto.NewStatus == "CONCILIADA_CLIENTE")
        {
            incident.IsResolved = true;
            incident.ResolvedDateUtc ??= DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(dto.Notes))
                incident.ResolutionSummary = dto.Notes;
        }

        await _dbContext.SaveChangesAsync(ct);
        return await GetIncidentByIdAsync(incident.Id, ct);
    }

    public async Task<Result<TripOperationalIncidentDto>> ResolveIncidentAsync(ResolveTripOperationalIncidentDto dto, CancellationToken ct = default)
    {
        var validator = new ResolveTripOperationalIncidentValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<TripOperationalIncidentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var companyId = GetEffectiveCompanyId();
        var incident = await _dbContext.TripOperationalIncidents
            .FirstOrDefaultAsync(x => x.Id == dto.IncidentId && x.CompanyId == companyId && !x.IsDeleted, ct);

        if (incident == null)
            return Result<TripOperationalIncidentDto>.Failure($"Incidencia operativa #{dto.IncidentId} no encontrada.");

        incident.Status = "RESUELTA";
        incident.IsResolved = true;
        incident.ResolvedDateUtc = DateTime.UtcNow;
        incident.ResolutionSummary = dto.ResolutionSummary;
        incident.RootCauseCategory = dto.RootCauseCategory;
        incident.UpdatedAtUtc = DateTime.UtcNow;
        incident.UpdatedBy = _tenantContext.CurrentUser;

        await _dbContext.SaveChangesAsync(ct);
        return await GetIncidentByIdAsync(incident.Id, ct);
    }
}
