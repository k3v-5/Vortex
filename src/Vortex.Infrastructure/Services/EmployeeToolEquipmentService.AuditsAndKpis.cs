using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class EmployeeToolEquipmentService
{
    #region Auditorías de Cabina y NOM-068

    public async Task<PagedResult<VehicleAccessoryAuditRecordDto>> GetAuditsPagedAsync(int companyId, int? unitId, DateTime? fromDate, DateTime? toDate, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.VehicleAccessoryAuditRecords
                .Where(a => a.CompanyId == companyId && !a.IsDeleted);

            if (unitId.HasValue && unitId.Value > 0)
            {
                query = query.Where(a => a.UnitId == unitId.Value);
            }

            if (fromDate.HasValue)
            {
                query = query.Where(a => a.AuditDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(a => a.AuditDate <= toDate.Value);
            }

            var totalCount = await query.CountAsync(ct);
            var audits = await query
                .OrderByDescending(a => a.AuditDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new VehicleAccessoryAuditRecordDto(
                    a.Id,
                    a.CompanyId,
                    a.UnitId,
                    a.UnitEco,
                    a.OperatorEmployeeId,
                    a.OperatorFullName,
                    a.InspectorEmployeeId,
                    a.InspectorFullName,
                    a.AuditDate,
                    a.HasExtinguisherValid,
                    a.ExtinguisherExpirationDate,
                    a.HasReflectiveTriangles,
                    a.ReflectiveTrianglesCount,
                    a.HasJumperCables,
                    a.HasHydraulicJack,
                    a.HasSatellitePadlockGps,
                    a.HasHazmatSpillKit,
                    a.MissingItemsCount,
                    a.TotalMissingCost,
                    a.CalculatedPayrollDeduction,
                    a.ResultStatus,
                    a.ResultStatus.ToString(),
                    a.CorrectiveActionNotes
                ))
                .ToListAsync(ct);

            return new PagedResult<VehicleAccessoryAuditRecordDto>(audits, totalCount, pageNumber, pageSize);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al paginar auditorías de accesorios de unidad para empresa {CompanyId}", companyId);
            return PagedResult<VehicleAccessoryAuditRecordDto>.Empty(pageNumber, pageSize);
        }
    }

    public async Task<Result<VehicleAccessoryAuditRecordDto>> CreateCabAuditAsync(CreateVehicleAccessoryAuditRequest request, string currentUser, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IToolEquipmentPolicy>(request.CompanyId);

            var audit = new VehicleAccessoryAuditRecord
            {
                CompanyId = request.CompanyId,
                UnitId = request.UnitId,
                UnitEco = request.UnitEco.Trim(),
                OperatorEmployeeId = request.OperatorEmployeeId,
                OperatorFullName = request.OperatorFullName?.Trim(),
                InspectorEmployeeId = request.InspectorEmployeeId,
                InspectorFullName = request.InspectorFullName.Trim(),
                AuditDate = request.AuditDate,
                HasExtinguisherValid = request.HasExtinguisherValid,
                ExtinguisherExpirationDate = request.ExtinguisherExpirationDate,
                HasReflectiveTriangles = request.HasReflectiveTriangles,
                ReflectiveTrianglesCount = request.ReflectiveTrianglesCount,
                HasJumperCables = request.HasJumperCables,
                HasHydraulicJack = request.HasHydraulicJack,
                HasSatellitePadlockGps = request.HasSatellitePadlockGps,
                HasHazmatSpillKit = request.HasHazmatSpillKit,
                MissingItemsCount = request.MissingItemsCount,
                TotalMissingCost = request.TotalMissingCost,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = currentUser ?? "SYSTEM"
            };

            var (isCompliant, reason) = policy.EvaluateCabCompliance(audit);

            if (!isCompliant || audit.MissingItemsCount > 0)
            {
                audit.ResultStatus = audit.MissingItemsCount > 0 ? AuditResultStatus.NoConformeFaltantes : AuditResultStatus.ConObservaciones;
                audit.CorrectiveActionNotes = string.IsNullOrWhiteSpace(request.CorrectiveActionNotes)
                    ? reason
                    : $"{request.CorrectiveActionNotes.Trim()} | {reason}";

                if (audit.TotalMissingCost > 0)
                {
                    audit.CalculatedPayrollDeduction = policy.CalculatePayrollDeduction(audit.TotalMissingCost, request.IsGrossNegligence);
                }
            }
            else
            {
                audit.ResultStatus = AuditResultStatus.Conforme;
                audit.CorrectiveActionNotes = request.CorrectiveActionNotes?.Trim();
            }

            _dbContext.VehicleAccessoryAuditRecords.Add(audit);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new VehicleAccessoryAuditRecordDto(
                audit.Id,
                audit.CompanyId,
                audit.UnitId,
                audit.UnitEco,
                audit.OperatorEmployeeId,
                audit.OperatorFullName,
                audit.InspectorEmployeeId,
                audit.InspectorFullName,
                audit.AuditDate,
                audit.HasExtinguisherValid,
                audit.ExtinguisherExpirationDate,
                audit.HasReflectiveTriangles,
                audit.ReflectiveTrianglesCount,
                audit.HasJumperCables,
                audit.HasHydraulicJack,
                audit.HasSatellitePadlockGps,
                audit.HasHazmatSpillKit,
                audit.MissingItemsCount,
                audit.TotalMissingCost,
                audit.CalculatedPayrollDeduction,
                audit.ResultStatus,
                audit.ResultStatus.ToString(),
                audit.CorrectiveActionNotes
            );

            return Result<VehicleAccessoryAuditRecordDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar auditoría de accesorios en cabina");
            return Result<VehicleAccessoryAuditRecordDto>.Failure($"Error al registrar auditoría: {ex.Message}");
        }
    }

    #endregion

    #region KPIs y Tablero Ejecutivo

    public async Task<Result<ToolEquipmentSummaryKpisDto>> GetSummaryKpisAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var totalCategories = await _dbContext.ToolEquipmentCategories
                .CountAsync(c => c.CompanyId == companyId && !c.IsDeleted, ct);

            var totalItems = await _dbContext.ToolEquipmentItems
                .CountAsync(i => i.CompanyId == companyId && !i.IsDeleted, ct);

            var availableItems = await _dbContext.ToolEquipmentItems
                .CountAsync(i => i.CompanyId == companyId && !i.IsDeleted && i.Status == ToolItemStatus.Disponible, ct);

            var activeAssignments = await _dbContext.ToolEquipmentAssignments
                .CountAsync(a => a.CompanyId == companyId && !a.IsDeleted && (a.Status == AssignmentStatus.Vigente || a.Status == AssignmentStatus.Reasignado), ct);

            var missingItems = await _dbContext.ToolEquipmentItems
                .CountAsync(i => i.CompanyId == companyId && !i.IsDeleted && i.Status == ToolItemStatus.Extraviado, ct);

            var pendingAudits = await _dbContext.VehicleAccessoryAuditRecords
                .CountAsync(a => a.CompanyId == companyId && !a.IsDeleted && a.ResultStatus != AuditResultStatus.Conforme, ct);

            var totalPayrollDeductions = await _dbContext.ToolEquipmentAssignmentItems
                .Where(d => d.CompanyId == companyId && !d.IsDeleted && d.IsChargeableToEmployee)
                .SumAsync(d => (decimal?)d.PenaltyChargeAmount, ct) ?? 0m;

            var kpis = new ToolEquipmentSummaryKpisDto(
                totalCategories,
                totalItems,
                availableItems,
                activeAssignments,
                missingItems,
                pendingAudits,
                totalPayrollDeductions
            );

            return Result<ToolEquipmentSummaryKpisDto>.Success(kpis);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs de herramientas para empresa {CompanyId}", companyId);
            return Result<ToolEquipmentSummaryKpisDto>.Failure($"Error al calcular KPIs: {ex.Message}");
        }
    }

    #endregion

    private static ToolEquipmentAssignmentDto MapToAssignmentDto(ToolEquipmentAssignment a)
    {
        var details = a.Details
            .Where(d => !d.IsDeleted)
            .Select(d => new ToolEquipmentAssignmentItemDto(
                d.Id,
                d.AssignmentId,
                d.ToolEquipmentItemId,
                d.ToolEquipmentItem?.ItemCode ?? string.Empty,
                d.ToolEquipmentItem?.Name ?? string.Empty,
                d.ToolEquipmentItem?.SerialNumber,
                d.ToolEquipmentItem?.Brand,
                d.ToolEquipmentItem?.Model,
                d.QuantityAssigned,
                d.QuantityReturned,
                d.UnitCost,
                d.ConditionAtDelivery,
                d.ConditionAtReturn,
                d.IsChargeableToEmployee,
                d.PenaltyChargeAmount,
                d.ChargePayrollNotes,
                d.Observations,
                d.Status
            ))
            .ToList();

        var totalCost = details.Sum(d => d.QuantityAssigned * d.UnitCost);

        return new ToolEquipmentAssignmentDto(
            a.Id,
            a.CompanyId,
            a.Folio,
            a.AssignmentType,
            a.AssignmentType.ToString(),
            a.EmployeeId,
            a.EmployeeFullName,
            a.EmployeePosition,
            a.UnitId,
            a.UnitPlateOrEco,
            a.AssignmentDate,
            a.ExpectedReturnDate,
            a.ActualReturnDate,
            a.Status,
            a.Status.ToString(),
            a.Notes,
            a.DigitalSignatureHash,
            a.ResponsibleSignerName,
            a.SignedAtUtc,
            details.Count,
            totalCost,
            details
        );
    }
}
