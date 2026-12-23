using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class ThirdPartyCarrierService
{
    public async Task<Result<IReadOnlyList<OwnerOrderCandidateLegacyDto>>> QueryOrdersForOwnerLinkLegacyAsync(
        int companyId,
        int? ownerId = null,
        int? orderId = null,
        string? purchaseOrderRef = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<OwnerOrderCandidateLegacyDto>>.Failure("Empresa requerida.", "VALIDATION_ERROR");

        var query = _context.AssignmentOrders
            .AsNoTracking()
            .Where(o => o.CompanyId == companyId && !o.IsDeleted);

        if (orderId.HasValue && orderId.Value > 0)
            query = query.Where(o => o.Id == orderId.Value);
        if (!string.IsNullOrWhiteSpace(purchaseOrderRef))
        {
            var term = purchaseOrderRef.Trim().ToUpperInvariant();
            query = query.Where(o => o.Folio.ToUpper().Contains(term));
        }

        var orders = await query.OrderByDescending(o => o.Id).Take(100).ToListAsync(ct);

        HashSet<int> linkedOrderIds = new();
        if (ownerId.HasValue && ownerId.Value > 0)
        {
            var linked = await _context.SubcontractedTripAssignments
                .AsNoTracking()
                .Where(a => a.CompanyId == companyId && a.ThirdPartyCarrierId == ownerId.Value && !a.IsDeleted)
                .Select(a => a.TripAssignmentOrderId)
                .ToListAsync(ct);
            linkedOrderIds = linked.ToHashSet();
        }

        var rows = orders.Select(o => new OwnerOrderCandidateLegacyDto(
            o.Id,
            o.Folio,
            o.Folio,
            o.TripType,
            o.Status,
            o.Origin ?? string.Empty,
            o.Destination ?? string.Empty,
            linkedOrderIds.Contains(o.Id))).ToList();

        return Result<IReadOnlyList<OwnerOrderCandidateLegacyDto>>.Success(rows);
    }

    public async Task<Result<IReadOnlyList<OwnerLinkedOrderLegacyDto>>> ListOwnerLinkedOrdersLegacyAsync(
        int companyId,
        int ownerId,
        int? orderId = null,
        string? purchaseOrderRef = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || ownerId <= 0)
            return Result<IReadOnlyList<OwnerLinkedOrderLegacyDto>>.Failure(
                "Para consultar, debe de seleccionar primero un Propietario.",
                "MISSING_OWNER");

        var query = _context.SubcontractedTripAssignments
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && a.ThirdPartyCarrierId == ownerId && !a.IsDeleted);

        if (orderId.HasValue && orderId.Value > 0)
            query = query.Where(a => a.TripAssignmentOrderId == orderId.Value);
        if (!string.IsNullOrWhiteSpace(purchaseOrderRef))
        {
            var term = purchaseOrderRef.Trim().ToUpperInvariant();
            query = query.Where(a => a.InstructionSheetNumber.ToUpper().Contains(term) || a.AssignmentFolio.ToUpper().Contains(term));
        }

        var rows = await query
            .OrderByDescending(a => a.Id)
            .Select(a => new OwnerLinkedOrderLegacyDto(
                a.Id, a.TripAssignmentOrderId, a.ThirdPartyCarrierId, a.AssignmentFolio,
                a.InstructionSheetNumber, a.ClientName, a.OriginCity, a.DestinationCity, a.Status))
            .ToListAsync(ct);

        return Result<IReadOnlyList<OwnerLinkedOrderLegacyDto>>.Success(rows);
    }

    public async Task<Result<OwnerLinkedOrderLegacyDto>> LinkOrderToOwnerLegacyAsync(
        RelateOrderOwnerLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.OrderId <= 0)
            return Result<OwnerLinkedOrderLegacyDto>.Failure("Ocurrio un error al intentar obtener los datos del pedido.", "INVALID_ORDER");
        if (request.OwnerId <= 0)
            return Result<OwnerLinkedOrderLegacyDto>.Failure("Para relacionar, debe de seleccionar primero un Propietario.", "MISSING_OWNER");

        var order = await _context.AssignmentOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == request.OrderId && o.CompanyId == request.CompanyId && !o.IsDeleted, ct);
        if (order is null)
            return Result<OwnerLinkedOrderLegacyDto>.Failure("Pedido no encontrado.", "NOT_FOUND");

        var ownerExists = await _context.FleetOwnerProfiles.AnyAsync(o => o.Id == request.OwnerId && o.CompanyId == request.CompanyId && !o.IsDeleted, ct)
                          || await _context.ThirdPartyCarriers.AnyAsync(c => c.Id == request.OwnerId && c.CompanyId == request.CompanyId && !c.IsDeleted, ct);
        if (!ownerExists)
            return Result<OwnerLinkedOrderLegacyDto>.Failure("Propietario no encontrado.", "OWNER_NOT_FOUND");

        var alreadyLinked = await _context.SubcontractedTripAssignments.AnyAsync(
            a => a.CompanyId == request.CompanyId
                 && a.ThirdPartyCarrierId == request.OwnerId
                 && a.TripAssignmentOrderId == request.OrderId
                 && !a.IsDeleted,
            ct);
        if (alreadyLinked)
            return Result<OwnerLinkedOrderLegacyDto>.Failure("El pedido ya está relacionado al propietario seleccionado.", "DUPLICATE_LINK");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var link = new SubcontractedTripAssignment
        {
            CompanyId = request.CompanyId,
            AssignmentFolio = order.Folio,
            ThirdPartyCarrierId = request.OwnerId,
            TripAssignmentOrderId = order.Id,
            ClientName = $"PROPIETARIO #{request.OwnerId}",
            OriginCity = order.Origin ?? "ORIGEN",
            DestinationCity = order.Destination ?? "DESTINO",
            InstructionSheetNumber = string.IsNullOrWhiteSpace(request.PurchaseOrderRef) ? order.Folio : request.PurchaseOrderRef.Trim(),
            Status = "ASIGNADO",
            CreatedBy = actor
        };

        _context.SubcontractedTripAssignments.Add(link);
        await _context.SaveChangesAsync(ct);

        return Result<OwnerLinkedOrderLegacyDto>.Success(new OwnerLinkedOrderLegacyDto(
            link.Id, link.TripAssignmentOrderId, link.ThirdPartyCarrierId, link.AssignmentFolio,
            link.InstructionSheetNumber, link.ClientName, link.OriginCity, link.DestinationCity, link.Status));
    }

    public async Task<Result<string>> UnlinkOrderFromOwnerLegacyAsync(
        RelateOrderOwnerLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.OrderId <= 0)
            return Result<string>.Failure("Ocurrio un error al intentar obtener los datos del pedido.", "INVALID_ORDER");
        if (request.OwnerId <= 0)
            return Result<string>.Failure("Para relacionar, debe de seleccionar primero un Propietario.", "MISSING_OWNER");

        var link = await _context.SubcontractedTripAssignments.FirstOrDefaultAsync(
            a => a.CompanyId == request.CompanyId
                 && a.ThirdPartyCarrierId == request.OwnerId
                 && a.TripAssignmentOrderId == request.OrderId
                 && !a.IsDeleted,
            ct);
        if (link is null)
            return Result<string>.Failure("Relación pedido-propietario no encontrada.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        link.IsDeleted = true;
        link.DeletedAtUtc = DateTime.UtcNow;
        link.DeletedBy = actor;
        link.Status = "ELIMINADO";
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success("Relación pedido-propietario eliminada correctamente.");
    }
}
