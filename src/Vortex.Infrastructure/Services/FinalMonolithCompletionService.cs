using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.FinalMonolithCompletion.Dtos;
using Vortex.Application.Features.FinalMonolithCompletion.Services;
using Vortex.Application.Tenancy;
using Vortex.Common;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class FinalMonolithCompletionService : IFinalMonolithCompletionService
{
    private readonly VortexDbContext _db;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly ITenantContext _tenantContext;

    public FinalMonolithCompletionService(
        VortexDbContext db,
        ITenantPolicyProvider policyProvider,
        ITenantContext tenantContext)
    {
        _db = db;
        _policyProvider = policyProvider;
        _tenantContext = tenantContext;
    }

    public async Task<FinalMonolithKpiSummaryDto> GetKpiSummaryAsync(CancellationToken ct = default)
    {
        var companyId = _tenantContext.CurrentCompanyId;

        var openIncidents = await _db.OperationalIncidentReports
            .Where(x => x.CompanyId == companyId && x.Status != "CERRADA" && x.Status != "CANCELADA")
            .CountAsync(ct);

        var today = DateTime.UtcNow.Date;
        var checklistsToday = await _db.VehicleInspectionChecklists
            .Where(x => x.CompanyId == companyId && x.InspectionDateUtc >= today)
            .CountAsync(ct);

        var digitalEvidences = await _db.DigitalEvidenceAttachments
            .Where(x => x.CompanyId == companyId && x.Status == "VIGENTE")
            .CountAsync(ct);

        var savingsFundWorkers = await _db.SavingsFundPeriodEnrollments
            .Where(x => x.CompanyId == companyId && x.Status == "ACTIVO")
            .CountAsync(ct);

        var totalAdvances = await _db.TravelAdvanceConsolidations
            .Where(x => x.CompanyId == companyId && x.Status != "CANCELADO")
            .SumAsync(x => (decimal?)x.TotalUnifiedAmountMxn, ct) ?? 0;

        var activeSupplements = await _db.CommercialAgreementSupplements
            .Where(x => x.CompanyId == companyId && x.Status == "VIGENTE")
            .CountAsync(ct);

        var publishedArticles = await _db.SystemChangelogAndHelpArticles
            .Where(x => x.CompanyId == companyId && x.Status == "PUBLICADO")
            .CountAsync(ct);

        return new FinalMonolithKpiSummaryDto(
            openIncidents,
            checklistsToday,
            digitalEvidences,
            savingsFundWorkers,
            totalAdvances,
            activeSupplements,
            publishedArticles
        );
    }

    public async Task<IReadOnlyList<OperationalIncidentReportDto>> GetIncidentsAsync(string? status = null, CancellationToken ct = default)
    {
        var companyId = _tenantContext.CurrentCompanyId;
        var query = _db.OperationalIncidentReports.AsNoTracking().Where(x => x.CompanyId == companyId);
        if (!string.IsNullOrEmpty(status))
            query = query.Where(x => x.Status == status);

        return await query
            .OrderByDescending(x => x.IncidentDateUtc)
            .Select(x => new OperationalIncidentReportDto(
                x.Id,
                x.CompanyId,
                x.IncidentFolio,
                x.IncidentType,
                x.SeverityLevel,
                x.Description,
                x.ImmediateActionTaken,
                x.TractorEconomicNumber,
                x.TrailerEconomicNumber,
                x.OperatorName,
                x.LocationCorridor,
                x.EstimatedDamageCostMxn,
                x.ReportedByUserId,
                x.IncidentDateUtc,
                x.Status
            ))
            .ToListAsync(ct);
    }

    public async Task<Result<OperationalIncidentReportDto>> CreateIncidentAsync(CreateIncidentReportRequest request, CancellationToken ct = default)
    {
        var companyId = _tenantContext.CurrentCompanyId;
        var policy = _policyProvider.GetPolicy<IFinalMonolithCompletionPolicy>(companyId);

        var severity = request.SeverityLevel.ToUpperInvariant();
        if (request.EstimatedDamageCostMxn >= policy.CriticalIncidentEscalationDamageMxn)
        {
            severity = "CRITICA";
        }

        var incident = new OperationalIncidentReport
        {
            CompanyId = companyId,
            IncidentFolio = request.IncidentFolio,
            IncidentType = request.IncidentType,
            SeverityLevel = severity,
            Description = request.Description,
            ImmediateActionTaken = request.ImmediateActionTaken,
            TractorEconomicNumber = request.TractorEconomicNumber,
            TrailerEconomicNumber = request.TrailerEconomicNumber,
            OperatorName = request.OperatorName,
            LocationCorridor = request.LocationCorridor,
            EstimatedDamageCostMxn = request.EstimatedDamageCostMxn,
            ReportedByUserId = _tenantContext.CurrentUser,
            IncidentDateUtc = DateTime.UtcNow,
            Status = "REGISTRADA"
        };

        _db.OperationalIncidentReports.Add(incident);
        await _db.SaveChangesAsync(ct);

        return Result<OperationalIncidentReportDto>.Success(new OperationalIncidentReportDto(
            incident.Id,
            incident.CompanyId,
            incident.IncidentFolio,
            incident.IncidentType,
            incident.SeverityLevel,
            incident.Description,
            incident.ImmediateActionTaken,
            incident.TractorEconomicNumber,
            incident.TrailerEconomicNumber,
            incident.OperatorName,
            incident.LocationCorridor,
            incident.EstimatedDamageCostMxn,
            incident.ReportedByUserId,
            incident.IncidentDateUtc,
            incident.Status
        ));
    }

    public async Task<IReadOnlyList<VehicleInspectionChecklistDto>> GetChecklistsAsync(string? tractorNumber = null, CancellationToken ct = default)
    {
        var query = _db.VehicleInspectionChecklists.AsNoTracking();
        if (!string.IsNullOrEmpty(tractorNumber))
            query = query.Where(x => x.TractorEconomicNumber == tractorNumber);

        return await query
            .OrderByDescending(x => x.InspectionDateUtc)
            .Select(x => new VehicleInspectionChecklistDto(
                x.Id,
                x.CompanyId,
                x.ChecklistFolio,
                x.InspectionType,
                x.TractorEconomicNumber,
                x.InspectorName,
                x.CurrentOdometerKm,
                x.AllTiresApproved,
                x.BrakesSystemApproved,
                x.LightsElectricalApproved,
                x.DocumentationCompleteApproved,
                x.CriticalDefectsCount,
                x.OverallAssessment,
                x.Observations,
                x.InspectionDateUtc,
                x.Status
            ))
            .ToListAsync(ct);
    }

    public async Task<Result<VehicleInspectionChecklistDto>> CreateChecklistAsync(CreateInspectionChecklistRequest request, CancellationToken ct = default)
    {
        var companyId = _tenantContext.CurrentCompanyId;

        var assessment = request.CriticalDefectsCount > 0 ? "RECHAZADO_CORRECTIVO" : request.OverallAssessment;

        var checklist = new VehicleInspectionChecklist
        {
            CompanyId = companyId,
            ChecklistFolio = request.ChecklistFolio,
            InspectionType = request.InspectionType,
            TractorEconomicNumber = request.TractorEconomicNumber,
            InspectorName = request.InspectorName,
            CurrentOdometerKm = request.CurrentOdometerKm,
            AllTiresApproved = request.AllTiresApproved,
            BrakesSystemApproved = request.BrakesSystemApproved,
            LightsElectricalApproved = request.LightsElectricalApproved,
            DocumentationCompleteApproved = request.DocumentationCompleteApproved,
            CriticalDefectsCount = request.CriticalDefectsCount,
            OverallAssessment = assessment,
            Observations = request.Observations,
            InspectionDateUtc = DateTime.UtcNow,
            Status = "CONCLUIDO"
        };

        _db.VehicleInspectionChecklists.Add(checklist);
        await _db.SaveChangesAsync(ct);

        return Result<VehicleInspectionChecklistDto>.Success(new VehicleInspectionChecklistDto(
            checklist.Id,
            checklist.CompanyId,
            checklist.ChecklistFolio,
            checklist.InspectionType,
            checklist.TractorEconomicNumber,
            checklist.InspectorName,
            checklist.CurrentOdometerKm,
            checklist.AllTiresApproved,
            checklist.BrakesSystemApproved,
            checklist.LightsElectricalApproved,
            checklist.DocumentationCompleteApproved,
            checklist.CriticalDefectsCount,
            checklist.OverallAssessment,
            checklist.Observations,
            checklist.InspectionDateUtc,
            checklist.Status
        ));
    }
}
