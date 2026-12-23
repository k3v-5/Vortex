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
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class FleetAccessoryAndEquipmentService : IFleetAccessoryAndEquipmentService
{
    public async Task<PagedResult<AccessoryInspectionComplianceDto>> GetInspectionCompliancesPagedAsync(
        long companyId,
        long? unitId,
        string? status,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = _dbContext.AccessoryInspectionCompliances
            .Where(c => c.CompanyId == companyId && !c.IsDeleted);

        if (unitId.HasValue)
        {
            query = query.Where(c => c.VehicleUnitId == unitId.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(c => c.Status == status);
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(c => c.InspectionDateUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new AccessoryInspectionComplianceDto(
                c.Id,
                c.CompanyId,
                c.InspectionFolio,
                c.VehicleUnitId,
                c.VehicleEcoNumber,
                c.InspectionType,
                c.AccessoryId,
                c.AccessoryName,
                c.IsMandatory,
                c.IsPresent,
                c.IsCalibratedOrCompliant,
                c.HasDocumentationInCab,
                c.DiscrepancyReason,
                c.InspectorId,
                c.InspectorName,
                c.InspectionDateUtc,
                c.Status
            ))
            .ToListAsync(ct);

        return PagedResult<AccessoryInspectionComplianceDto>.Create(items, total, page, pageSize);
    }

    public async Task<Result<AccessoryInspectionComplianceDto>> CreateInspectionComplianceAsync(long companyId, RecordInspectionComplianceRequest request, string user, CancellationToken ct = default)
    {
        var val = await _inspectionValidator.ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<AccessoryInspectionComplianceDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var accessory = await _dbContext.FleetAccessories
            .FirstOrDefaultAsync(a => a.CompanyId == companyId && a.Id == request.AccessoryId && !a.IsDeleted, ct);

        var status = (request.IsPresent && request.IsCalibratedOrCompliant) ? "Compliant" : "NonCompliantDefect";

        var compliance = new AccessoryInspectionCompliance
        {
            CompanyId = companyId,
            InspectionFolio = request.InspectionFolio.Trim(),
            VehicleUnitId = request.VehicleUnitId,
            VehicleEcoNumber = request.VehicleEcoNumber ?? string.Empty,
            InspectionType = request.InspectionType ?? "PreTripInspection",
            AccessoryId = request.AccessoryId,
            AccessoryName = accessory?.Name ?? "Accesorio Desconocido",
            IsMandatory = request.IsMandatory,
            IsPresent = request.IsPresent,
            IsCalibratedOrCompliant = request.IsCalibratedOrCompliant,
            HasDocumentationInCab = request.HasDocumentationInCab,
            DiscrepancyReason = request.DiscrepancyReason ?? string.Empty,
            InspectorId = request.InspectorId,
            InspectorName = request.InspectorName ?? user,
            InspectionDateUtc = DateTime.UtcNow,
            Status = status,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _dbContext.AccessoryInspectionCompliances.Add(compliance);

        var audit = new AccessoryAuditLog
        {
            CompanyId = companyId,
            EntityName = nameof(AccessoryInspectionCompliance),
            EntityId = compliance.Id,
            Action = "RECORD_INSPECTION_COMPLIANCE",
            Details = $"Inspección de accesorio {compliance.AccessoryName} en unidad {request.VehicleEcoNumber}: {status}",
            AuditHash = Guid.NewGuid().ToString("N"),
            TimestampUtc = DateTime.UtcNow,
            PerformedBy = user
        };
        _dbContext.AccessoryAuditLogs.Add(audit);

        await _dbContext.SaveChangesAsync(ct);

        var dto = new AccessoryInspectionComplianceDto(
            compliance.Id,
            compliance.CompanyId,
            compliance.InspectionFolio,
            compliance.VehicleUnitId,
            compliance.VehicleEcoNumber,
            compliance.InspectionType,
            compliance.AccessoryId,
            compliance.AccessoryName,
            compliance.IsMandatory,
            compliance.IsPresent,
            compliance.IsCalibratedOrCompliant,
            compliance.HasDocumentationInCab,
            compliance.DiscrepancyReason,
            compliance.InspectorId,
            compliance.InspectorName,
            compliance.InspectionDateUtc,
            compliance.Status
        );

        return Result<AccessoryInspectionComplianceDto>.Success(dto);
    }

    public async Task<VehicleDispatchCheckResultDto> ValidateUnitDispatchComplianceAsync(
        long companyId,
        long unitId,
        bool isRefrigerated,
        bool isHazardous,
        bool isCrossBorderCtpat,
        CancellationToken ct = default)
    {
        var installedAccessories = await _dbContext.VehicleAccessoryAssignments
            .Where(a => a.CompanyId == companyId && a.VehicleUnitId == unitId && a.Status == AccessoryAssignmentStatus.Active && !a.IsDeleted)
            .ToListAsync(ct);

        var ecoNumber = installedAccessories.FirstOrDefault()?.VehicleEcoNumber ?? $"UNIDAD-{unitId}";
        var policy = _tenantPolicyProvider.GetPolicy<IFleetAccessoryAndEquipmentPolicy>((int)companyId);

        var (isAllowed, reason) = policy.ValidateVehicleDispatch(installedAccessories, isRefrigerated, isHazardous, isCrossBorderCtpat);

        var missing = new List<string>();
        if (!isAllowed)
        {
            missing.Add(reason);
        }

        return new VehicleDispatchCheckResultDto(
            isAllowed,
            reason,
            ecoNumber,
            missing
        );
    }
}
