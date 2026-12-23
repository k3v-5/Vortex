using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.LoadPlanningAndLogistics.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class LoadPlanningAndLogisticsService
{
    public async Task<Result<LogisticsLoadPlanDto>> ValidateAndDispatchLoadPlanAsync(ValidateAndDispatchLoadPlanRequest request, int companyId, CancellationToken cancellationToken = default)
    {
        try
        {
            var plan = await _dbContext.LogisticsLoadPlans
                .FirstOrDefaultAsync(p => p.Id == request.LoadPlanId && p.CompanyId == companyId, cancellationToken);

            if (plan == null)
            {
                return Result<LogisticsLoadPlanDto>.Failure($"No se encontró el plan de carga #{request.LoadPlanId}.");
            }

            var policy = _tenantPolicyProvider.GetPolicy<ILoadPlanningAndLogisticsPolicy>(companyId);

            if (policy.EnforceRiggingEquipmentPreInspection(companyId))
            {
                var riggingActive = await _dbContext.CargoRiggingEquipmentAssignments
                    .AnyAsync(r => r.CompanyId == companyId && r.AssignedTractorOrTrailerNumber == plan.AssignedCarHaulerMadrinaNumber && r.Status == "Asignado", cancellationToken);

                if (!riggingActive)
                {
                    _logger.LogWarning("Política de rigging: La madrina {Madrina} no tiene asignación de equipos de amarre verificada.", plan.AssignedCarHaulerMadrinaNumber);
                }
            }

            var rawSignature = $"{companyId}:{plan.PlanFolio}:{request.SupervisorName}:{DateTime.UtcNow:O}:{request.DispatchNotes}";
                        var signatureHex = Vortex.Common.Security.AuditDigestHelper.ComputeHexUpper(rawSignature);

            plan.Status = "Despachado";
            plan.ActualDepartureDateUtc = DateTime.UtcNow;
            plan.SupervisorValidationSignature = signatureHex;
            plan.UpdatedAtUtc = DateTime.UtcNow;
            plan.UpdatedBy = request.SupervisorName;

            var orders = await _dbContext.TransportOrderRequests
                .Where(o => o.AssociatedLoadPlanId == plan.Id && o.CompanyId == companyId)
                .ToListAsync(cancellationToken);

            foreach (var order in orders)
            {
                order.Status = "EnTransito";
                order.UpdatedAtUtc = DateTime.UtcNow;
                order.UpdatedBy = request.SupervisorName;
            }

            var vins = await _dbContext.VehicleVinTrackingItems
                .Where(v => v.AssociatedLoadPlanId == plan.Id && v.CompanyId == companyId)
                .ToListAsync(cancellationToken);

            foreach (var vin in vins)
            {
                vin.Status = "EnTransito";
                vin.UpdatedAtUtc = DateTime.UtcNow;
                vin.UpdatedBy = request.SupervisorName;
            }

            var madrina = await _dbContext.CarHaulerMadrinaYardItems
                .FirstOrDefaultAsync(m => m.CompanyId == companyId && m.MadrinaNumber == plan.AssignedCarHaulerMadrinaNumber, cancellationToken);
            if (madrina != null)
            {
                madrina.OperationalStatus = "EnRuta";
                madrina.CurrentOccupiedSlots = plan.LoadedVehicleCount;
                madrina.UpdatedAtUtc = DateTime.UtcNow;
                madrina.UpdatedBy = request.SupervisorName;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new LogisticsLoadPlanDto(
                plan.Id,
                plan.CompanyId,
                plan.PlanFolio,
                plan.Description,
                plan.OriginTerminal,
                plan.DestinationTerminal,
                plan.ScheduledDepartureDateUtc,
                plan.ActualDepartureDateUtc,
                plan.AssignedTractorNumber,
                plan.AssignedCarHaulerMadrinaNumber,
                plan.AssignedOperatorName,
                plan.MaxVehicleCapacity,
                plan.LoadedVehicleCount,
                plan.TotalWeightKg,
                plan.Status,
                plan.SupervisorValidationSignature,
                plan.CreatedAtUtc,
                plan.CreatedBy
            );

            return Result<LogisticsLoadPlanDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al validar y despachar plan de carga #{LoadPlanId}", request.LoadPlanId);
            return Result<LogisticsLoadPlanDto>.Failure("Ocurrió un error al autorizar el despacho del plan de carga.");
        }
    }

    public async Task<Result<PagedResult<CargoRiggingEquipmentAssignmentDto>>> GetEquipmentAssignmentsAsync(int companyId, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.CargoRiggingEquipmentAssignments
                .Where(r => r.CompanyId == companyId);

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(r => r.AssignedDateUtc)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new CargoRiggingEquipmentAssignmentDto(
                    r.Id,
                    r.CompanyId,
                    r.AssignmentFolio,
                    r.EquipmentType,
                    r.SerialOrCode,
                    r.Quantity,
                    r.AssignedTractorOrTrailerNumber,
                    r.AssignedOperatorName,
                    r.AssignedDateUtc,
                    r.ReturnDateUtc,
                    r.Status,
                    r.InspectionConditionNotes,
                    r.CreatedAtUtc,
                    r.CreatedBy
                ))
                .ToListAsync(cancellationToken);

            var pagedResult = new PagedResult<CargoRiggingEquipmentAssignmentDto>(items, totalCount, pageNumber, pageSize);
            return Result<PagedResult<CargoRiggingEquipmentAssignmentDto>>.Success(pagedResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar asignaciones de equipos de amarre");
            return Result<PagedResult<CargoRiggingEquipmentAssignmentDto>>.Failure("Ocurrió un error al consultar los equipos de rigging.");
        }
    }

    public async Task<Result<CargoRiggingEquipmentAssignmentDto>> CreateEquipmentAssignmentAsync(CreateCargoRiggingEquipmentAssignmentRequest request, string userName, CancellationToken cancellationToken = default)
    {
        try
        {
            var eq = new CargoRiggingEquipmentAssignment
            {
                CompanyId = request.CompanyId,
                AssignmentFolio = request.AssignmentFolio.Trim(),
                EquipmentType = request.EquipmentType.Trim(),
                SerialOrCode = request.SerialOrCode?.Trim() ?? string.Empty,
                Quantity = request.Quantity,
                AssignedTractorOrTrailerNumber = request.AssignedTractorOrTrailerNumber?.Trim() ?? string.Empty,
                AssignedOperatorName = request.AssignedOperatorName?.Trim() ?? string.Empty,
                AssignedDateUtc = DateTime.UtcNow,
                Status = "Asignado",
                InspectionConditionNotes = request.InspectionConditionNotes ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = userName
            };

            _dbContext.CargoRiggingEquipmentAssignments.Add(eq);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new CargoRiggingEquipmentAssignmentDto(
                eq.Id,
                eq.CompanyId,
                eq.AssignmentFolio,
                eq.EquipmentType,
                eq.SerialOrCode,
                eq.Quantity,
                eq.AssignedTractorOrTrailerNumber,
                eq.AssignedOperatorName,
                eq.AssignedDateUtc,
                eq.ReturnDateUtc,
                eq.Status,
                eq.InspectionConditionNotes,
                eq.CreatedAtUtc,
                eq.CreatedBy
            );

            return Result<CargoRiggingEquipmentAssignmentDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar asignación de equipo de amarre {Folio}", request.AssignmentFolio);
            return Result<CargoRiggingEquipmentAssignmentDto>.Failure("Ocurrió un error al registrar la asignación de equipo de amarre.");
        }
    }

    public async Task<Result<PagedResult<CargoTypeClassificationDto>>> GetCargoClassificationsAsync(int companyId, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.CargoTypeClassifications
                .Where(c => c.CompanyId == companyId);

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(c => c.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CargoTypeClassificationDto(
                    c.Id,
                    c.CompanyId,
                    c.CargoCode,
                    c.Name,
                    c.Category,
                    c.MaxAllowableWeightKg,
                    c.RequiresSpecialRiggingPermit,
                    c.IsActive,
                    c.Description,
                    c.CreatedAtUtc,
                    c.CreatedBy
                ))
                .ToListAsync(cancellationToken);

            var pagedResult = new PagedResult<CargoTypeClassificationDto>(items, totalCount, pageNumber, pageSize);
            return Result<PagedResult<CargoTypeClassificationDto>>.Success(pagedResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar clasificaciones de carga");
            return Result<PagedResult<CargoTypeClassificationDto>>.Failure("Ocurrió un error al consultar las clasificaciones de carga.");
        }
    }

    public async Task<Result<CargoTypeClassificationDto>> CreateCargoClassificationAsync(CreateCargoTypeClassificationRequest request, string userName, CancellationToken cancellationToken = default)
    {
        try
        {
            var classification = new CargoTypeClassification
            {
                CompanyId = request.CompanyId,
                CargoCode = request.CargoCode.Trim().ToUpperInvariant(),
                Name = request.Name.Trim(),
                Category = request.Category?.Trim() ?? "Automotriz",
                MaxAllowableWeightKg = request.MaxAllowableWeightKg,
                RequiresSpecialRiggingPermit = request.RequiresSpecialRiggingPermit,
                IsActive = true,
                Description = request.Description ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = userName
            };

            _dbContext.CargoTypeClassifications.Add(classification);
            await _dbContext.SaveChangesAsync(cancellationToken);

            var dto = new CargoTypeClassificationDto(
                classification.Id,
                classification.CompanyId,
                classification.CargoCode,
                classification.Name,
                classification.Category,
                classification.MaxAllowableWeightKg,
                classification.RequiresSpecialRiggingPermit,
                classification.IsActive,
                classification.Description,
                classification.CreatedAtUtc,
                classification.CreatedBy
            );

            return Result<CargoTypeClassificationDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar clasificación de carga {CargoCode}", request.CargoCode);
            return Result<CargoTypeClassificationDto>.Failure("Ocurrió un error al registrar el tipo de carga.");
        }
    }
}
