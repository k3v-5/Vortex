using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Tenancy;
using Vortex.Common;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class PreTripInspectionService : IPreTripInspectionService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _tenantPolicyProvider;

    public PreTripInspectionService(VortexDbContext dbContext, ITenantPolicyProvider tenantPolicyProvider)
    {
        _dbContext = dbContext;
        _tenantPolicyProvider = tenantPolicyProvider;
    }

    public async Task<Result<PreTripVehicleInspectionResponseDto>> CreatePreTripInspectionAsync(RegisterPreTripInspectionDto dto, CancellationToken ct = default)
    {
        if (dto.CompanyId <= 0)
            return Result<PreTripVehicleInspectionResponseDto>.Failure("El Id de empresa es obligatorio.");

        var policy = _tenantPolicyProvider.GetPolicy<IPreTripInspectionPolicy>(dto.CompanyId);

        var domainItems = dto.Items.Select((item, idx) => new PreTripInspectionItem
        {
            CompanyId = dto.CompanyId,
            SystemCategory = item.SystemCategory,
            ItemCode = item.ItemCode,
            ItemDescription = item.ItemDescription,
            IsApproved = item.IsApproved,
            Severity = item.Severity,
            DefectDescription = item.DefectDescription,
            CorrectiveActionRequired = item.CorrectiveActionRequired,
            WorkOrderId = item.WorkOrderId,
            OrderIndex = idx + 1
        }).ToList();

        var inspection = new PreTripVehicleInspection
        {
            CompanyId = dto.CompanyId,
            UnitId = dto.UnitId,
            UnitEconomicNumber = dto.UnitEconomicNumber,
            Trailer1Id = dto.Trailer1Id,
            Trailer1EconomicNumber = dto.Trailer1EconomicNumber,
            DollyId = dto.DollyId,
            DollyEconomicNumber = dto.DollyEconomicNumber,
            Trailer2Id = dto.Trailer2Id,
            Trailer2EconomicNumber = dto.Trailer2EconomicNumber,
            DriverId = dto.DriverId,
            DriverFullName = dto.DriverFullName,
            InspectorId = dto.InspectorId,
            InspectorFullName = dto.InspectorFullName,
            InspectionYardCode = dto.InspectionYardCode,
            InspectionDateUtc = DateTime.UtcNow,
            OdometerKm = dto.OdometerKm,
            InspectorDigitalSignature = dto.InspectorDigitalSignature,
            DriverDigitalSignature = dto.DriverDigitalSignature,
            ExpirationDateUtc = DateTime.UtcNow.AddHours(policy.ValidityHours),
            Notes = dto.Notes
        };

        var eval = policy.EvaluateInspection(inspection, domainItems);
        inspection.OverallStatusLamp = eval.OverallStatusLamp;
        inspection.DispatchReleaseApproved = eval.IsDispatchAllowed;
        inspection.DispatchBlockedReason = eval.BlockReason;
        inspection.RequiresWorkOrder = eval.RequiresWorkOrder;

        int count = await _dbContext.PreTripVehicleInspections
            .IgnoreQueryFilters()
            .CountAsync(x => x.CompanyId == dto.CompanyId, ct);
        inspection.InspectionFolio = $"INSP-{DateTime.UtcNow.Year}-{(count + 1):D5}";

        if (eval.RequiresWorkOrder)
        {
            inspection.GeneratedWorkOrderFolio = $"OT-MTTO-{DateTime.UtcNow.Year}-{(count + 1):D4}";
        }

        foreach (var item in domainItems)
        {
            inspection.Items.Add(item);
        }

        _dbContext.PreTripVehicleInspections.Add(inspection);
        await _dbContext.SaveChangesAsync(ct);

        return Result<PreTripVehicleInspectionResponseDto>.Success(MapInspectionToDto(inspection));
    }

    public async Task<Result<PreTripVehicleInspectionResponseDto>> GetPreTripInspectionByIdAsync(int id, CancellationToken ct = default)
    {
        var inspection = await _dbContext.PreTripVehicleInspections
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.Id == id, ct);

        if (inspection == null)
            return Result<PreTripVehicleInspectionResponseDto>.Failure($"No se encontró la inspección con ID {id}.");

        return Result<PreTripVehicleInspectionResponseDto>.Success(MapInspectionToDto(inspection));
    }

    public async Task<PagedResult<PreTripVehicleInspectionResponseDto>> GetPreTripInspectionsAsync(int companyId, string? unit, string? status, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var query = _dbContext.PreTripVehicleInspections
            .Include(i => i.Items)
            .Where(i => companyId == 0 || i.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(unit))
            query = query.Where(i => i.UnitEconomicNumber.Contains(unit));

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(i => i.OverallStatusLamp == status);

        int totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(i => i.InspectionDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var dtos = items.Select(MapInspectionToDto).ToList();
        return new PagedResult<PreTripVehicleInspectionResponseDto>(dtos, totalCount, page, pageSize);
    }

    public async Task<Result<PreTripVehicleInspectionResponseDto>> ValidatePreTripInspectionValidityForDispatchAsync(int unitId, int companyId, CancellationToken ct = default)
    {
        var activeInspection = await _dbContext.PreTripVehicleInspections
            .Include(i => i.Items)
            .Where(i => (companyId == 0 || i.CompanyId == companyId) && i.UnitId == unitId)
            .OrderByDescending(i => i.InspectionDateUtc)
            .FirstOrDefaultAsync(ct);

        if (activeInspection == null)
            return Result<PreTripVehicleInspectionResponseDto>.Failure($"La unidad {unitId} no cuenta con ninguna inspección físico-mecánica registrada.");

        if (!activeInspection.DispatchReleaseApproved)
            return Result<PreTripVehicleInspectionResponseDto>.Failure($"La inspección {activeInspection.InspectionFolio} no autorizó el despacho: {activeInspection.DispatchBlockedReason}");

        if (activeInspection.ExpirationDateUtc <= DateTime.UtcNow)
            return Result<PreTripVehicleInspectionResponseDto>.Failure($"La inspección {activeInspection.InspectionFolio} expiró el {activeInspection.ExpirationDateUtc:yyyy-MM-dd HH:mm}. Requiere re-inspección.");

        return Result<PreTripVehicleInspectionResponseDto>.Success(MapInspectionToDto(activeInspection));
    }

    public async Task<Result<PreTripInspectionDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var inspQuery = _dbContext.PreTripVehicleInspections.Where(i => companyId == 0 || i.CompanyId == companyId);
        int totalInspections = await inspQuery.CountAsync(ct);
        int approvedDispatches = await inspQuery.CountAsync(i => i.DispatchReleaseApproved, ct);
        int blockedDispatches = await inspQuery.CountAsync(i => !i.DispatchReleaseApproved, ct);
        int activeWo = await inspQuery.CountAsync(i => i.RequiresWorkOrder, ct);
        int expiredCount = await inspQuery.CountAsync(i => i.ExpirationDateUtc <= DateTime.UtcNow, ct);

        int ctpatCount = await _dbContext.Security17PointInspections
            .Where(s => companyId == 0 || s.CompanyId == companyId)
            .CountAsync(ct);

        var checklists = await _dbContext.OperationalSafetyChecklists
            .Where(c => companyId == 0 || c.CompanyId == companyId)
            .Select(c => c.ComplianceScore)
            .ToListAsync(ct);

        decimal avgScore = checklists.Any() ? Math.Round(checklists.Average(), 2) : 100.0m;

        var summary = new PreTripInspectionDashboardSummaryDto(
            TotalInspectionsConducted: totalInspections,
            TotalApprovedDispatches: approvedDispatches,
            TotalBlockedDispatches: blockedDispatches,
            TotalSecurity17PointInspections: ctpatCount,
            ActiveWorkOrdersGenerated: activeWo,
            AverageInspectionComplianceRate: avgScore,
            ExpiredInspectionsCount: expiredCount
        );

        return Result<PreTripInspectionDashboardSummaryDto>.Success(summary);
    }

    private static PreTripVehicleInspectionResponseDto MapInspectionToDto(PreTripVehicleInspection i)
    {
        var items = i.Items.Select(item => new PreTripInspectionItemDto(
            item.SystemCategory,
            item.ItemCode,
            item.ItemDescription,
            item.IsApproved,
            item.Severity,
            item.DefectDescription,
            item.CorrectiveActionRequired,
            item.WorkOrderId,
            item.OrderIndex
        )).ToList();

        return new PreTripVehicleInspectionResponseDto(
            i.Id,
            i.CompanyId,
            i.InspectionFolio,
            i.UnitId,
            i.UnitEconomicNumber,
            i.Trailer1Id,
            i.Trailer1EconomicNumber,
            i.DollyId,
            i.DollyEconomicNumber,
            i.Trailer2Id,
            i.Trailer2EconomicNumber,
            i.DriverId,
            i.DriverFullName,
            i.InspectorId,
            i.InspectorFullName,
            i.InspectionYardCode,
            i.InspectionDateUtc,
            i.OdometerKm,
            i.OverallStatusLamp,
            i.DispatchReleaseApproved,
            i.DispatchBlockedReason,
            i.RequiresWorkOrder,
            i.GeneratedWorkOrderFolio,
            i.ExpirationDateUtc,
            i.InspectorDigitalSignature,
            i.DriverDigitalSignature,
            i.Notes,
            items,
            i.CreatedAtUtc
        );
    }
}
