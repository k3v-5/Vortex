using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
    #region Asignaciones y Resguardos

    public async Task<PagedResult<ToolEquipmentAssignmentDto>> GetAssignmentsPagedAsync(int companyId, int? employeeId, int? unitId, AssignmentStatus? status, string? searchTerm, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.ToolEquipmentAssignments
                .Include(a => a.Details)
                    .ThenInclude(d => d.ToolEquipmentItem)
                .Where(a => a.CompanyId == companyId && !a.IsDeleted);

            if (employeeId.HasValue && employeeId.Value > 0)
            {
                query = query.Where(a => a.EmployeeId == employeeId.Value);
            }

            if (unitId.HasValue && unitId.Value > 0)
            {
                query = query.Where(a => a.UnitId == unitId.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(a => a.Status == status.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(a => a.Folio.ToLower().Contains(term)
                    || (a.EmployeeFullName != null && a.EmployeeFullName.ToLower().Contains(term))
                    || (a.UnitPlateOrEco != null && a.UnitPlateOrEco.ToLower().Contains(term))
                    || (a.ResponsibleSignerName != null && a.ResponsibleSignerName.ToLower().Contains(term)));
            }

            var totalCount = await query.CountAsync(ct);
            var assignments = await query
                .OrderByDescending(a => a.AssignmentDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var dtos = assignments.Select(a => MapToAssignmentDto(a)).ToList();

            return new PagedResult<ToolEquipmentAssignmentDto>(dtos, totalCount, pageNumber, pageSize);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al paginar asignaciones de resguardo para empresa {CompanyId}", companyId);
            return PagedResult<ToolEquipmentAssignmentDto>.Empty(pageNumber, pageSize);
        }
    }

    public async Task<Result<ToolEquipmentAssignmentDto>> GetAssignmentByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        try
        {
            var assignment = await _dbContext.ToolEquipmentAssignments
                .Include(a => a.Details)
                    .ThenInclude(d => d.ToolEquipmentItem)
                .FirstOrDefaultAsync(a => a.Id == id && a.CompanyId == companyId && !a.IsDeleted, ct);

            if (assignment == null)
            {
                return Result<ToolEquipmentAssignmentDto>.Failure("Acta de resguardo no encontrada.");
            }

            return Result<ToolEquipmentAssignmentDto>.Success(MapToAssignmentDto(assignment));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar asignación {AssignmentId}", id);
            return Result<ToolEquipmentAssignmentDto>.Failure($"Error al consultar asignación: {ex.Message}");
        }
    }

    public async Task<Result<ToolEquipmentAssignmentDto>> CreateAssignmentAsync(CreateToolEquipmentAssignmentRequest request, string currentUser, CancellationToken ct = default)
    {
        try
        {
            if (request.Items == null || !request.Items.Any())
            {
                return Result<ToolEquipmentAssignmentDto>.Failure("Debe incluir al menos un artículo para asignar en la responsiva.");
            }

            var count = await _dbContext.ToolEquipmentAssignments
                .CountAsync(a => a.CompanyId == request.CompanyId, ct);
            var folio = $"RESP-{DateTime.UtcNow.Year}-{(count + 1):D5}";

            var signer = string.IsNullOrWhiteSpace(request.ResponsibleSignerName)
                ? (request.EmployeeFullName ?? "CUSTODIO_GENERAL")
                : request.ResponsibleSignerName;
            var signaturePayload = $"{folio}|{request.CompanyId}|{request.AssignmentDate:O}|{signer}|{request.Items.Count}";
            var signatureHash = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(signaturePayload);

            var assignment = new ToolEquipmentAssignment
            {
                CompanyId = request.CompanyId,
                Folio = folio,
                AssignmentType = request.AssignmentType,
                EmployeeId = request.EmployeeId,
                EmployeeFullName = request.EmployeeFullName?.Trim(),
                EmployeePosition = request.EmployeePosition?.Trim(),
                UnitId = request.UnitId,
                UnitPlateOrEco = request.UnitPlateOrEco?.Trim(),
                AssignmentDate = request.AssignmentDate,
                ExpectedReturnDate = request.ExpectedReturnDate,
                Status = AssignmentStatus.Vigente,
                Notes = request.Notes?.Trim(),
                DigitalSignatureHash = signatureHash,
                ResponsibleSignerName = signer,
                SignedAtUtc = DateTime.UtcNow,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = currentUser ?? "SYSTEM"
            };

            foreach (var itemRow in request.Items)
            {
                var toolItem = await _dbContext.ToolEquipmentItems
                    .FirstOrDefaultAsync(i => i.Id == itemRow.ToolEquipmentItemId && i.CompanyId == request.CompanyId && !i.IsDeleted, ct);

                if (toolItem != null)
                {
                    toolItem.Status = ToolItemStatus.Asignado;
                    toolItem.CurrentCondition = itemRow.ConditionAtDelivery;
                    toolItem.UpdatedAtUtc = DateTime.UtcNow;
                    toolItem.UpdatedBy = currentUser ?? "SYSTEM";
                }

                assignment.Details.Add(new ToolEquipmentAssignmentItem
                {
                    CompanyId = request.CompanyId,
                    ToolEquipmentItemId = itemRow.ToolEquipmentItemId,
                    QuantityAssigned = itemRow.QuantityAssigned,
                    QuantityReturned = 0m,
                    UnitCost = itemRow.UnitCost > 0 ? itemRow.UnitCost : (toolItem?.ReplacementCost ?? 0m),
                    ConditionAtDelivery = itemRow.ConditionAtDelivery,
                    Status = "ASIGNADO",
                    Observations = itemRow.Observations?.Trim(),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = currentUser ?? "SYSTEM"
                });
            }

            _dbContext.ToolEquipmentAssignments.Add(assignment);
            await _dbContext.SaveChangesAsync(ct);

            return await GetAssignmentByIdAsync(assignment.Id, request.CompanyId, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar acta de asignación de herramientas");
            return Result<ToolEquipmentAssignmentDto>.Failure($"Error al generar acta de asignación: {ex.Message}");
        }
    }

    public async Task<Result<ToolEquipmentAssignmentDto>> ReturnAssignmentAsync(ReturnToolEquipmentAssignmentRequest request, string currentUser, CancellationToken ct = default)
    {
        try
        {
            var assignment = await _dbContext.ToolEquipmentAssignments
                .Include(a => a.Details)
                    .ThenInclude(d => d.ToolEquipmentItem)
                .FirstOrDefaultAsync(a => a.Id == request.AssignmentId && a.CompanyId == request.CompanyId && !a.IsDeleted, ct);

            if (assignment == null)
            {
                return Result<ToolEquipmentAssignmentDto>.Failure("Acta de resguardo no encontrada.");
            }

            var policy = _policyProvider.GetPolicy<IToolEquipmentPolicy>(request.CompanyId);
            bool hasMissingOrDamaged = false;

            foreach (var returnedRow in request.ReturnedItems)
            {
                var detail = assignment.Details.FirstOrDefault(d => d.Id == returnedRow.AssignmentItemId);
                if (detail == null) continue;

                detail.QuantityReturned = returnedRow.QuantityReturned;
                detail.ConditionAtReturn = returnedRow.ConditionAtReturn;
                detail.IsChargeableToEmployee = returnedRow.IsChargeableToEmployee;
                detail.ChargePayrollNotes = returnedRow.ChargePayrollNotes?.Trim();
                detail.UpdatedAtUtc = DateTime.UtcNow;
                detail.UpdatedBy = currentUser ?? "SYSTEM";

                if (returnedRow.ConditionAtReturn == ItemCondition.Danado || returnedRow.ConditionAtReturn == ItemCondition.Inservible || returnedRow.QuantityReturned < detail.QuantityAssigned)
                {
                    hasMissingOrDamaged = true;
                    detail.Status = returnedRow.QuantityReturned < detail.QuantityAssigned ? "EXTRAVIADO" : "DANADO";

                    if (detail.IsChargeableToEmployee)
                    {
                        var diffQty = Math.Max(0, detail.QuantityAssigned - returnedRow.QuantityReturned);
                        var costBasis = diffQty > 0 ? (diffQty * detail.UnitCost) : (detail.UnitCost * 0.5m);
                        detail.PenaltyChargeAmount = returnedRow.PenaltyChargeAmount > 0 
                            ? returnedRow.PenaltyChargeAmount 
                            : policy.CalculatePayrollDeduction(costBasis, isGrossNegligence: false);
                    }
                }
                else
                {
                    detail.Status = "DEVUELTO";
                }

                if (detail.ToolEquipmentItem != null)
                {
                    if (detail.Status == "DEVUELTO")
                    {
                        detail.ToolEquipmentItem.Status = ToolItemStatus.Disponible;
                        detail.ToolEquipmentItem.CurrentCondition = returnedRow.ConditionAtReturn;
                    }
                    else if (detail.Status == "EXTRAVIADO")
                    {
                        detail.ToolEquipmentItem.Status = ToolItemStatus.Extraviado;
                    }
                    else if (detail.Status == "DANADO")
                    {
                        detail.ToolEquipmentItem.Status = ToolItemStatus.EnReparacion;
                        detail.ToolEquipmentItem.CurrentCondition = returnedRow.ConditionAtReturn;
                    }
                    detail.ToolEquipmentItem.UpdatedAtUtc = DateTime.UtcNow;
                    detail.ToolEquipmentItem.UpdatedBy = currentUser ?? "SYSTEM";
                }
            }

            assignment.ActualReturnDate = request.ActualReturnDate;
            assignment.Status = hasMissingOrDamaged ? AssignmentStatus.ConFaltantes : AssignmentStatus.Devuelto;
            if (!string.IsNullOrWhiteSpace(request.GeneralNotes))
            {
                assignment.Notes = string.IsNullOrEmpty(assignment.Notes)
                    ? request.GeneralNotes.Trim()
                    : $"{assignment.Notes} | {request.GeneralNotes.Trim()}";
            }
            assignment.UpdatedAtUtc = DateTime.UtcNow;
            assignment.UpdatedBy = currentUser ?? "SYSTEM";

            await _dbContext.SaveChangesAsync(ct);

            return Result<ToolEquipmentAssignmentDto>.Success(MapToAssignmentDto(assignment));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al procesar devolución de resguardo {AssignmentId}", request.AssignmentId);
            return Result<ToolEquipmentAssignmentDto>.Failure($"Error al procesar devolución: {ex.Message}");
        }
    }

    public async Task<Result<ToolEquipmentAssignmentDto>> TransferCustodyAsync(TransferCustodyRequest request, string currentUser, CancellationToken ct = default)
    {
        try
        {
            var assignment = await _dbContext.ToolEquipmentAssignments
                .Include(a => a.Details)
                    .ThenInclude(d => d.ToolEquipmentItem)
                .FirstOrDefaultAsync(a => a.Id == request.AssignmentId && a.CompanyId == request.CompanyId && !a.IsDeleted, ct);

            if (assignment == null)
            {
                return Result<ToolEquipmentAssignmentDto>.Failure("Acta de resguardo no encontrada.");
            }

            var transfer = new CustodyTransferHistory
            {
                CompanyId = request.CompanyId,
                AssignmentId = assignment.Id,
                PreviousEmployeeId = assignment.EmployeeId,
                PreviousEmployeeName = assignment.EmployeeFullName,
                NewEmployeeId = request.NewEmployeeId,
                NewEmployeeName = request.NewEmployeeName?.Trim(),
                UnitId = request.NewUnitId ?? assignment.UnitId,
                UnitEco = request.NewUnitEco?.Trim() ?? assignment.UnitPlateOrEco,
                TransferDate = DateTime.UtcNow,
                Reason = request.Reason.Trim(),
                AuthorizedBy = request.AuthorizedBy?.Trim() ?? currentUser ?? "SUPERVISOR",
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = currentUser ?? "SYSTEM"
            };

            _dbContext.CustodyTransferHistories.Add(transfer);

            if (request.NewEmployeeId.HasValue)
            {
                assignment.EmployeeId = request.NewEmployeeId.Value;
                assignment.EmployeeFullName = request.NewEmployeeName?.Trim() ?? assignment.EmployeeFullName;
            }

            if (request.NewUnitId.HasValue)
            {
                assignment.UnitId = request.NewUnitId.Value;
                assignment.UnitPlateOrEco = request.NewUnitEco?.Trim() ?? assignment.UnitPlateOrEco;
            }

            assignment.Status = AssignmentStatus.Reasignado;
            assignment.Notes = string.IsNullOrEmpty(assignment.Notes)
                ? $"Reasignado: {request.Reason.Trim()}"
                : $"{assignment.Notes} | Reasignado: {request.Reason.Trim()}";
            assignment.UpdatedAtUtc = DateTime.UtcNow;
            assignment.UpdatedBy = currentUser ?? "SYSTEM";

            foreach (var det in assignment.Details)
            {
                if (det.Status == "ASIGNADO")
                {
                    det.Status = "REASIGNADO";
                    det.UpdatedAtUtc = DateTime.UtcNow;
                    det.UpdatedBy = currentUser ?? "SYSTEM";
                }
            }

            await _dbContext.SaveChangesAsync(ct);

            return Result<ToolEquipmentAssignmentDto>.Success(MapToAssignmentDto(assignment));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al traspasar resguardo {AssignmentId}", request.AssignmentId);
            return Result<ToolEquipmentAssignmentDto>.Failure($"Error al realizar traspaso: {ex.Message}");
        }
    }

    public async Task<Result<IReadOnlyList<CustodyTransferHistoryDto>>> GetTransferHistoryAsync(int assignmentId, int companyId, CancellationToken ct = default)
    {
        try
        {
            var history = await _dbContext.CustodyTransferHistories
                .Where(h => h.AssignmentId == assignmentId && h.CompanyId == companyId && !h.IsDeleted)
                .OrderByDescending(h => h.TransferDate)
                .Select(h => new CustodyTransferHistoryDto(
                    h.Id,
                    h.CompanyId,
                    h.AssignmentId,
                    h.PreviousEmployeeId,
                    h.PreviousEmployeeName,
                    h.NewEmployeeId,
                    h.NewEmployeeName,
                    h.UnitId,
                    h.UnitEco,
                    h.TransferDate,
                    h.Reason,
                    h.AuthorizedBy,
                    h.Status
                ))
                .ToListAsync(ct);

            return Result<IReadOnlyList<CustodyTransferHistoryDto>>.Success(history);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar historial de traspasos para resguardo {AssignmentId}", assignmentId);
            return Result<IReadOnlyList<CustodyTransferHistoryDto>>.Failure($"Error al consultar historial: {ex.Message}");
        }
    }

    #endregion
}
