using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class WorkshopExternalServicesService
{
    public async Task<Result<IEnumerable<ExternalRepairWorkOrderDto>>> GetExternalWorkOrdersAsync(string? status, string? vendorRfc, CancellationToken ct = default)
    {
        try
        {
            var cid = CurrentCompanyId;
            var query = _context.ExternalRepairWorkOrders
                .Where(o => o.CompanyId == cid && !o.IsDeleted)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(o => o.Status == status);

            if (!string.IsNullOrWhiteSpace(vendorRfc))
                query = query.Where(o => o.VendorRfc == vendorRfc);

            var list = await query
                .OrderByDescending(o => o.CreatedAtUtc)
                .Select(o => MapOrderToDto(o))
                .ToListAsync(ct);

            return Result<IEnumerable<ExternalRepairWorkOrderDto>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al listar órdenes externas de taller");
            return Result<IEnumerable<ExternalRepairWorkOrderDto>>.Failure($"Error al consultar órdenes externas: {ex.Message}");
        }
    }

    public async Task<Result<ExternalRepairWorkOrderDto>> GetExternalWorkOrderByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var order = await _context.ExternalRepairWorkOrders
                .FirstOrDefaultAsync(o => o.Id == id && o.CompanyId == CurrentCompanyId && !o.IsDeleted, ct);

            if (order == null)
                return Result<ExternalRepairWorkOrderDto>.Failure($"No se encontró la orden de reparación externa con ID {id}.");

            return Result<ExternalRepairWorkOrderDto>.Success(MapOrderToDto(order));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar orden externa con ID {Id}", id);
            return Result<ExternalRepairWorkOrderDto>.Failure($"Error interno: {ex.Message}");
        }
    }

    public async Task<Result<ExternalRepairWorkOrderDto>> CreateExternalWorkOrderAsync(CreateExternalRepairWorkOrderDto dto, CancellationToken ct = default)
    {
        var val = await _createOrderValidator.ValidateAsync(dto, ct);
        if (!val.IsValid)
            return Result<ExternalRepairWorkOrderDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var policyVerdict = Policy.ValidateExternalWorkOrderCreation(dto.AuthorizedBudgetMxn, dto.FailureDescription, dto.FailureLocationHighway);
        if (policyVerdict.StartsWith("ERROR"))
            return Result<ExternalRepairWorkOrderDto>.Failure(policyVerdict);

        try
        {
            var cid = CurrentCompanyId;
            var currentYear = DateTime.UtcNow.Year;
            var sequence = await _context.ExternalRepairWorkOrders
                .Where(o => o.CompanyId == cid && o.CreatedAtUtc.Year == currentYear)
                .CountAsync(ct) + 1;

            var folio = $"ORD-EXT-{currentYear}-{sequence:D5}";
            var requiresApproval = policyVerdict.StartsWith("REQUIERE") || policyVerdict.StartsWith("REGLA");
            var initialStatus = requiresApproval ? "GENERADA" : "AUTORIZADA";

            string? digitalSeal = null;
            if (Policy.RequiresCryptographicDigitalSeal() || !requiresApproval)
            {
                digitalSeal = Policy.GenerateExternalOrderDigitalSeal(
                    folio,
                    dto.TractorPlate,
                    dto.VendorRfc,
                    dto.AuthorizedBudgetMxn,
                    dto.FailureLocationHighway,
                    dto.AuthorizedByUsername,
                    cid);
            }

            var entity = new ExternalRepairWorkOrder
            {
                CompanyId = cid,
                WorkOrderFolio = folio,
                UnitTractorId = dto.UnitTractorId,
                TractorEconomicNumber = dto.TractorEconomicNumber,
                TractorPlate = dto.TractorPlate,
                CurrentOdometerKm = dto.CurrentOdometerKm,
                VendorId = dto.VendorId,
                VendorName = dto.VendorName,
                VendorRfc = dto.VendorRfc,
                VendorContactPhone = dto.VendorContactPhone,
                DriverEmployeeId = dto.DriverEmployeeId,
                DriverFullName = dto.DriverFullName,
                ServiceCategory = dto.ServiceCategory,
                FailureDescription = dto.FailureDescription,
                FailureLocationHighway = dto.FailureLocationHighway,
                AuthorizedBudgetMxn = dto.AuthorizedBudgetMxn,
                ActualCostMxn = 0,
                Status = initialStatus,
                AuthorizedByUsername = requiresApproval ? string.Empty : dto.AuthorizedByUsername,
                AuthorizedAtUtc = requiresApproval ? null : DateTime.UtcNow,
                SelloDigitalSha256 = digitalSeal,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = dto.AuthorizedByUsername
            };

            _context.ExternalRepairWorkOrders.Add(entity);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Orden de mantenimiento externo creada: {Folio} para unidad {Plates} (Status: {Status})", folio, dto.TractorPlate, initialStatus);
            return Result<ExternalRepairWorkOrderDto>.Success(MapOrderToDto(entity));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear orden de mantenimiento externo");
            return Result<ExternalRepairWorkOrderDto>.Failure($"Fallo al persistir orden externa: {ex.Message}");
        }
    }

    public async Task<Result<ExternalRepairWorkOrderDto>> AuthorizeExternalWorkOrderAsync(AuthorizeExternalWorkOrderDto dto, CancellationToken ct = default)
    {
        var val = await _authOrderValidator.ValidateAsync(dto, ct);
        if (!val.IsValid)
            return Result<ExternalRepairWorkOrderDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        try
        {
            var order = await _context.ExternalRepairWorkOrders
                .FirstOrDefaultAsync(o => o.Id == dto.WorkOrderId && o.CompanyId == CurrentCompanyId && !o.IsDeleted, ct);

            if (order == null)
                return Result<ExternalRepairWorkOrderDto>.Failure($"No se encontró la orden externa con ID {dto.WorkOrderId}.");

            if (order.Status != "GENERADA")
                return Result<ExternalRepairWorkOrderDto>.Failure($"La orden {order.WorkOrderFolio} se encuentra en estatus '{order.Status}' y no puede autorizarse.");

            order.AuthorizedBudgetMxn = dto.ApprovedBudgetMxn;
            order.AuthorizedByUsername = dto.AuthorizedByUsername;
            order.AuthorizedAtUtc = DateTime.UtcNow;
            order.Status = "EN_TALLER_EXTERNO";
            order.UpdatedAtUtc = DateTime.UtcNow;
            order.UpdatedBy = dto.AuthorizedByUsername;

            order.SelloDigitalSha256 = Policy.GenerateExternalOrderDigitalSeal(
                order.WorkOrderFolio,
                order.TractorPlate,
                order.VendorRfc,
                order.AuthorizedBudgetMxn,
                order.FailureLocationHighway,
                order.AuthorizedByUsername,
                order.CompanyId);

            await _context.SaveChangesAsync(ct);
            return Result<ExternalRepairWorkOrderDto>.Success(MapOrderToDto(order));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al autorizar orden externa {Id}", dto.WorkOrderId);
            return Result<ExternalRepairWorkOrderDto>.Failure($"Error al autorizar orden externa: {ex.Message}");
        }
    }

    public async Task<Result<ExternalRepairWorkOrderDto>> CompleteExternalWorkOrderAsync(CompleteExternalWorkOrderDto dto, CancellationToken ct = default)
    {
        var val = await _completeOrderValidator.ValidateAsync(dto, ct);
        if (!val.IsValid)
            return Result<ExternalRepairWorkOrderDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        try
        {
            var order = await _context.ExternalRepairWorkOrders
                .FirstOrDefaultAsync(o => o.Id == dto.WorkOrderId && o.CompanyId == CurrentCompanyId && !o.IsDeleted, ct);

            if (order == null)
                return Result<ExternalRepairWorkOrderDto>.Failure($"No se encontró la orden externa {dto.WorkOrderId}.");

            order.ActualCostMxn = dto.ActualCostMxn;
            order.InvoiceUuid = dto.InvoiceUuid;
            order.CompletedAtUtc = DateTime.UtcNow;
            order.ReceivedAtUtc = DateTime.UtcNow;
            order.Status = string.IsNullOrWhiteSpace(dto.InvoiceUuid) ? "CONCLUIDA" : "CONCILIADA_CXP";
            order.UpdatedAtUtc = DateTime.UtcNow;
            order.UpdatedBy = dto.ReceivedByUsername;

            await _context.SaveChangesAsync(ct);
            return Result<ExternalRepairWorkOrderDto>.Success(MapOrderToDto(order));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al concluir orden externa {Id}", dto.WorkOrderId);
            return Result<ExternalRepairWorkOrderDto>.Failure($"Error al concluir orden externa: {ex.Message}");
        }
    }
}
