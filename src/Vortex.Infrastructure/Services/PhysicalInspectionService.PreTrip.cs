using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.PhysicalInspection;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class PhysicalInspectionService
{
    public async Task<Result<PagedResult<PreTripInspectionRecordDto>>> GetPreTripsPagedAsync(
        int companyId, int page, int pageSize, string? searchTerm = null, CancellationToken ct = default)
    {
        try
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _dbContext.PreTripInspectionRecords
                .Where(p => !p.IsDeleted && (companyId == 0 || p.CompanyId == companyId));

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLowerInvariant();
                query = query.Where(p => p.PreTripFolio.ToLower().Contains(term) ||
                                         p.UnitEconomicNumber.ToLower().Contains(term) ||
                                         p.OperatorName.ToLower().Contains(term) ||
                                         p.TrafficLightStatus.ToLower().Contains(term));
            }

            var totalCount = await query.CountAsync(ct);

            var preTrips = await query
                .OrderByDescending(p => p.InspectionDateTimeUtc)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var preTripIds = preTrips.Select(p => p.Id).ToList();

            var items = await _dbContext.PreTripChecklistItems
                .Where(x => !x.IsDeleted && preTripIds.Contains(x.PreTripInspectionRecordId))
                .ToListAsync(ct);

            var dtos = preTrips.Select(p =>
            {
                var relatedItems = items.Where(x => x.PreTripInspectionRecordId == p.Id).Select(MapPreTripItemToDto).ToList();
                return MapPreTripToDto(p, relatedItems);
            }).ToList();

            return Result<PagedResult<PreTripInspectionRecordDto>>.Success(
                new PagedResult<PreTripInspectionRecordDto>(dtos, totalCount, page, pageSize));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar registros pre-viaje paginados");
            return Result<PagedResult<PreTripInspectionRecordDto>>.Failure("Error al consultar inspecciones pre-viaje.");
        }
    }

    public async Task<Result<PreTripInspectionRecordDto>> GetPreTripByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        try
        {
            var preTrip = await _dbContext.PreTripInspectionRecords
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted && (companyId == 0 || p.CompanyId == companyId), ct);

            if (preTrip == null)
            {
                return Result<PreTripInspectionRecordDto>.Failure($"Inspección pre-viaje con ID {id} no encontrada.");
            }

            var items = await _dbContext.PreTripChecklistItems
                .Where(x => x.PreTripInspectionRecordId == id && !x.IsDeleted)
                .OrderBy(x => x.ActivitySequence)
                .ToListAsync(ct);

            var dto = MapPreTripToDto(preTrip, items.Select(MapPreTripItemToDto).ToList());
            return Result<PreTripInspectionRecordDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener inspección pre-viaje {Id}", id);
            return Result<PreTripInspectionRecordDto>.Failure("Error al consultar la inspección pre-viaje.");
        }
    }

    public async Task<Result<PreTripInspectionRecordDto>> CreatePreTripAsync(
        int companyId, CreatePreTripInspectionRecordCommand command, CancellationToken ct = default)
    {
        var validation = await _preTripValidator.ValidateAsync(command, ct);
        if (!validation.IsValid)
        {
            return Result<PreTripInspectionRecordDto>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var policy = _policyProvider.GetPolicy<IPhysicalInspectionPolicy>(companyId);

            int notGoodCount = 0;
            bool hasCriticalNg = false;

            if (command.Items != null && command.Items.Count > 0)
            {
                notGoodCount = command.Items.Count(i => i.IsNotGoodNg || !i.IsOk);
                hasCriticalNg = command.Items.Any(i => (i.IsNotGoodNg || !i.IsOk) &&
                    (i.ActivityName.Contains("Freno", StringComparison.OrdinalIgnoreCase) ||
                     i.ActivityName.Contains("Dirección", StringComparison.OrdinalIgnoreCase) ||
                     i.ActivityName.Contains("Quinta", StringComparison.OrdinalIgnoreCase) ||
                     i.ActivityName.Contains("Llanta", StringComparison.OrdinalIgnoreCase) ||
                     i.ActivityName.Contains("Fuga", StringComparison.OrdinalIgnoreCase)));
            }

            var eval = policy.EvaluatePreTripInspection(notGoodCount, hasCriticalNg);

            var now = DateTime.UtcNow;
            var folio = $"PTV-{now:yyyy}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
            var rawSig = $"{companyId}|{folio}|{command.UnitEconomicNumber}|{command.OperatorName}|{eval.TrafficLightStatus}|{eval.IsApprovedForDispatch}";
            var sig = ComputeSha256(rawSig);

            var preTrip = new PreTripInspectionRecord
            {
                CompanyId = companyId,
                PreTripFolio = folio,
                UnitId = command.UnitId,
                UnitEconomicNumber = command.UnitEconomicNumber.Trim(),
                OperatorId = command.OperatorId,
                OperatorName = command.OperatorName.Trim(),
                SupervisorId = command.SupervisorId,
                SupervisorName = command.SupervisorName?.Trim() ?? string.Empty,
                AssignmentOrderId = command.AssignmentOrderId,
                InspectionDateTimeUtc = now,
                OdometerKm = command.OdometerKm,
                TrafficLightStatus = eval.TrafficLightStatus,
                IsApprovedForDispatch = eval.IsApprovedForDispatch,
                RequiresImmediateShopWorkOrder = eval.RequiresImmediateShopWorkOrder,
                PreTripSignatureSha256 = sig,
                Comments = string.IsNullOrWhiteSpace(command.Comments) ? eval.StatusDescription : $"{command.Comments.Trim()} | {eval.StatusDescription}"
            };

            _dbContext.PreTripInspectionRecords.Add(preTrip);
            await _dbContext.SaveChangesAsync(ct);

            var itemDtos = new List<PreTripChecklistItemDto>();
            if (command.Items != null && command.Items.Count > 0)
            {
                foreach (var itemCmd in command.Items)
                {
                    var item = new PreTripChecklistItem
                    {
                        CompanyId = companyId,
                        PreTripInspectionRecordId = preTrip.Id,
                        ActivitySequence = itemCmd.ActivitySequence,
                        ActivityName = itemCmd.ActivityName.Trim(),
                        IsOk = itemCmd.IsOk,
                        IsNotGoodNg = itemCmd.IsNotGoodNg,
                        AssociatedWorkOrderId = (itemCmd.IsNotGoodNg && eval.RequiresImmediateShopWorkOrder) ? (20000 + preTrip.Id) : null,
                        Comments = itemCmd.Comments?.Trim() ?? string.Empty
                    };
                    _dbContext.PreTripChecklistItems.Add(item);
                    itemDtos.Add(MapPreTripItemToDto(item));
                }
                await _dbContext.SaveChangesAsync(ct);
            }

            return Result<PreTripInspectionRecordDto>.Success(MapPreTripToDto(preTrip, itemDtos));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear checklist pre-viaje para unidad {Unit}", command.UnitEconomicNumber);
            return Result<PreTripInspectionRecordDto>.Failure("No fue posible registrar la inspección pre-viaje.");
        }
    }
}
