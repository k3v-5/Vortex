using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.Procurement.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class ProcurementSupplierService
{
    public async Task<Result<List<SupplyRequisitionDto>>> GetRequisitionsAsync(int companyId, string? status = null, string? priority = null, CancellationToken ct = default)
    {
        try
        {
            var query = _dbContext.SupplyRequisitions
                .AsNoTracking()
                .Include(r => r.Items)
                .Where(r => r.CompanyId == companyId && !r.IsDeleted);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(r => r.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(priority))
            {
                query = query.Where(r => r.Priority == priority);
            }

            var requisitions = await query
                .OrderByDescending(r => r.RequestDate)
                .Select(r => new SupplyRequisitionDto(
                    r.Id,
                    r.CompanyId,
                    r.RequisitionFolio,
                    r.RequestedByWorkerId,
                    r.RequestedByWorkerName,
                    r.Department,
                    r.Priority,
                    r.TargetUnitId,
                    r.TargetUnitEconomicNumber,
                    r.RequestDate,
                    r.RequiredDate,
                    r.EstimatedTotalCost,
                    r.Status,
                    r.AuthorizedBy,
                    r.AuthorizedDate,
                    r.Justification,
                    r.Items.Count(i => !i.IsDeleted)))
                .ToListAsync(ct);

            return Result<List<SupplyRequisitionDto>>.Success(requisitions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar requisiciones para empresa {CompanyId}", companyId);
            return Result<List<SupplyRequisitionDto>>.Failure($"Error al consultar requisiciones: {ex.Message}");
        }
    }

    public async Task<Result<SupplyRequisitionDto>> CreateRequisitionAsync(CreateSupplyRequisitionRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ISupplierProcurementPolicy>(companyId);
            if (!policy.ValidateRequisitionUrgency(request.Priority, request.TargetUnitId, out var policyError))
            {
                return Result<SupplyRequisitionDto>.Failure(policyError);
            }

            var requisition = new SupplyRequisition
            {
                CompanyId = companyId,
                RequisitionFolio = request.RequisitionFolio,
                RequestedByWorkerId = request.RequestedByWorkerId,
                RequestedByWorkerName = request.RequestedByWorkerName,
                Department = request.Department,
                Priority = request.Priority,
                TargetUnitId = request.TargetUnitId,
                TargetUnitEconomicNumber = request.TargetUnitEconomicNumber,
                RequestDate = DateTime.UtcNow,
                RequiredDate = request.RequiredDate,
                EstimatedTotalCost = request.Items?.Sum(i => i.QuantityRequested * i.EstimatedUnitPrice) ?? 0m,
                Status = "SOLICITADA",
                Justification = request.Justification,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };

            if (request.Items != null && request.Items.Count > 0)
            {
                foreach (var it in request.Items)
                {
                    requisition.Items.Add(new SupplyRequisitionItem
                    {
                        CompanyId = companyId,
                        SupplyItemId = it.SupplyItemId,
                        SupplyItemCode = it.SupplyItemCode,
                        SupplyItemName = it.SupplyItemName,
                        QuantityRequested = it.QuantityRequested,
                        QuantityDispensed = 0m,
                        EstimatedUnitPrice = it.EstimatedUnitPrice,
                        Status = "PENDIENTE",
                        Notes = it.Notes,
                        CreatedAtUtc = DateTime.UtcNow,
                        CreatedBy = user
                    });
                }
            }

            _dbContext.SupplyRequisitions.Add(requisition);
            await _dbContext.SaveChangesAsync(ct);

            var dto = new SupplyRequisitionDto(
                requisition.Id,
                requisition.CompanyId,
                requisition.RequisitionFolio,
                requisition.RequestedByWorkerId,
                requisition.RequestedByWorkerName,
                requisition.Department,
                requisition.Priority,
                requisition.TargetUnitId,
                requisition.TargetUnitEconomicNumber,
                requisition.RequestDate,
                requisition.RequiredDate,
                requisition.EstimatedTotalCost,
                requisition.Status,
                requisition.AuthorizedBy,
                requisition.AuthorizedDate,
                requisition.Justification,
                requisition.Items.Count
            );

            return Result<SupplyRequisitionDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear requisición de insumos {Folio}", request.RequisitionFolio);
            return Result<SupplyRequisitionDto>.Failure($"Error al crear requisición: {ex.Message}");
        }
    }

    public async Task<Result<SupplyRequisitionDto>> AuthorizeRequisitionAsync(AuthorizeRequisitionRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var requisition = await _dbContext.SupplyRequisitions
                .Include(r => r.Items)
                .FirstOrDefaultAsync(r => r.Id == request.RequisitionId && r.CompanyId == companyId && !r.IsDeleted, ct)
                ?? throw new KeyNotFoundException($"No se encontró la requisición con ID {request.RequisitionId}.");

            requisition.Status = request.Approve ? "AUTORIZADA" : "RECHAZADA";
            requisition.AuthorizedBy = request.AuthorizedBy;
            requisition.AuthorizedDate = DateTime.UtcNow;
            if (!string.IsNullOrWhiteSpace(request.Justification))
            {
                requisition.Justification = string.IsNullOrWhiteSpace(requisition.Justification)
                    ? request.Justification
                    : $"{requisition.Justification} | Dictamen: {request.Justification}";
            }
            requisition.UpdatedAtUtc = DateTime.UtcNow;
            requisition.UpdatedBy = user;

            await _dbContext.SaveChangesAsync(ct);

            var dto = new SupplyRequisitionDto(
                requisition.Id,
                requisition.CompanyId,
                requisition.RequisitionFolio,
                requisition.RequestedByWorkerId,
                requisition.RequestedByWorkerName,
                requisition.Department,
                requisition.Priority,
                requisition.TargetUnitId,
                requisition.TargetUnitEconomicNumber,
                requisition.RequestDate,
                requisition.RequiredDate,
                requisition.EstimatedTotalCost,
                requisition.Status,
                requisition.AuthorizedBy,
                requisition.AuthorizedDate,
                requisition.Justification,
                requisition.Items.Count(i => !i.IsDeleted)
            );

            return Result<SupplyRequisitionDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar requisición {RequisitionId}", request.RequisitionId);
            return Result<SupplyRequisitionDto>.Failure($"Error al autorizar requisición: {ex.Message}");
        }
    }

    public async Task<Result<List<SupplyRequisitionItemDto>>> GetRequisitionItemsAsync(int companyId, int requisitionId, CancellationToken ct = default)
    {
        try
        {
            var items = await _dbContext.SupplyRequisitionItems
                .AsNoTracking()
                .Where(i => i.CompanyId == companyId && i.RequisitionId == requisitionId && !i.IsDeleted)
                .Select(i => new SupplyRequisitionItemDto(
                    i.Id,
                    i.CompanyId,
                    i.RequisitionId,
                    i.SupplyItemId,
                    i.SupplyItemCode,
                    i.SupplyItemName,
                    i.QuantityRequested,
                    i.QuantityDispensed,
                    i.EstimatedUnitPrice,
                    i.Status,
                    i.Notes))
                .ToListAsync(ct);

            return Result<List<SupplyRequisitionItemDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar partidas de requisición {RequisitionId}", requisitionId);
            return Result<List<SupplyRequisitionItemDto>>.Failure($"Error al consultar partidas: {ex.Message}");
        }
    }

    public async Task<Result<SupplyRequisitionItemDto>> DispenseRequisitionItemAsync(DispenseRequisitionItemRequest request, int companyId, string user, CancellationToken ct = default)
    {
        try
        {
            var item = await _dbContext.SupplyRequisitionItems
                .Include(i => i.Requisition)
                .FirstOrDefaultAsync(i => i.Id == request.ItemId && i.CompanyId == companyId && !i.IsDeleted, ct)
                ?? throw new KeyNotFoundException($"No se encontró la partida de requisición con ID {request.ItemId}.");

            item.QuantityDispensed += request.QuantityToDispense;
            if (item.QuantityDispensed >= item.QuantityRequested)
            {
                item.Status = "SURTIDO_TOTAL";
            }
            else
            {
                item.Status = "SURTIDO_PARCIAL";
            }

            if (!string.IsNullOrWhiteSpace(request.Notes))
            {
                item.Notes = request.Notes;
            }

            item.UpdatedAtUtc = DateTime.UtcNow;
            item.UpdatedBy = user;

            var supplyItem = await _dbContext.OperationalSupplyItems
                .FirstOrDefaultAsync(s => s.Id == item.SupplyItemId && s.CompanyId == companyId && !s.IsDeleted, ct);
            if (supplyItem != null)
            {
                supplyItem.CurrentStock = Math.Max(0, supplyItem.CurrentStock - request.QuantityToDispense);
                supplyItem.UpdatedAtUtc = DateTime.UtcNow;
                supplyItem.UpdatedBy = user;
            }

            await _dbContext.SaveChangesAsync(ct);

            var dto = new SupplyRequisitionItemDto(
                item.Id,
                item.CompanyId,
                item.RequisitionId,
                item.SupplyItemId,
                item.SupplyItemCode,
                item.SupplyItemName,
                item.QuantityRequested,
                item.QuantityDispensed,
                item.EstimatedUnitPrice,
                item.Status,
                item.Notes
            );

            return Result<SupplyRequisitionItemDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al surtir insumo de requisición");
            return Result<SupplyRequisitionItemDto>.Failure($"Error al surtir insumo: {ex.Message}");
        }
    }
}
