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

public partial class TripLogisticsService
{
    public async Task<Result<IReadOnlyList<FuelLoadBitacoraBrowseItemLegacyDto>>> QueryFuelLoadsForBitacoraLegacyAsync(
        int companyId,
        bool showLinked = false,
        int? loadId = null,
        int? tripMasterLogId = null,
        string? vendorSearch = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<FuelLoadBitacoraBrowseItemLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.TripFuelConciliationRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && !r.IsDeleted && r.Status != "OCULTA");

        query = showLinked
            ? query.Where(r => r.TripMasterLogId > 0)
            : query.Where(r => r.TripMasterLogId <= 0);

        if (loadId.HasValue && loadId.Value > 0)
            query = query.Where(r => r.Id == loadId.Value);
        if (tripMasterLogId.HasValue && tripMasterLogId.Value > 0)
            query = query.Where(r => r.TripMasterLogId == tripMasterLogId.Value);
        if (!string.IsNullOrWhiteSpace(vendorSearch))
        {
            var term = vendorSearch.Trim().ToUpperInvariant();
            query = query.Where(r => r.GasStationName.ToUpper().Contains(term) || r.FuelVoucherFolio.ToUpper().Contains(term));
        }
        if (startDateUtc.HasValue)
            query = query.Where(r => r.FuelDateUtc >= startDateUtc.Value.Date);
        if (endDateUtc.HasValue)
            query = query.Where(r => r.FuelDateUtc < endDateUtc.Value.Date.AddDays(1));

        var list = await query
            .OrderByDescending(r => r.FuelDateUtc)
            .Select(r => MapFuelLoadDto(r))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<FuelLoadBitacoraBrowseItemLegacyDto>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<FuelLoadBitacoraBrowseItemLegacyDto>>> AssignFuelLoadsToBitacoraLegacyAsync(
        BatchAssignFuelLoadsBitacoraLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<IReadOnlyList<FuelLoadBitacoraBrowseItemLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");
        if (request.LoadIds is null || request.LoadIds.Count == 0)
            return Result<IReadOnlyList<FuelLoadBitacoraBrowseItemLegacyDto>>.Failure("Debe seleccionar al menos una carga.", "EMPTY_SELECTION");
        if (request.TripMasterLogId <= 0)
            return Result<IReadOnlyList<FuelLoadBitacoraBrowseItemLegacyDto>>.Failure("Seleccione la bitácora a la cual se van a relacionar las cargas.", "MISSING_TRIP");

        var ids = request.LoadIds.Distinct().ToList();
        var records = await _dbContext.TripFuelConciliationRecords
            .Where(r => r.CompanyId == request.CompanyId && !r.IsDeleted && ids.Contains(r.Id))
            .ToListAsync(cancellationToken);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        foreach (var r in records)
        {
            r.TripMasterLogId = request.TripMasterLogId;
            r.AssignmentOrderId = request.AssignmentOrderId;
            r.IsConciliated = true;
            r.ConciliatedAtUtc = now;
            r.ConciliatedBy = actor;
            r.Status = "CONCILIADO";
            r.UpdatedAtUtc = now;
            r.UpdatedBy = actor;
        }

        if (records.Count > 0)
            await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<IReadOnlyList<FuelLoadBitacoraBrowseItemLegacyDto>>.Success(records.Select(MapFuelLoadDto).ToList());
    }

    public async Task<Result<string>> DetachFuelLoadsFromBitacoraLegacyAsync(
        BatchFuelLoadsActionLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<string>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");
        if (request.LoadIds is null || request.LoadIds.Count == 0)
            return Result<string>.Failure("Ninguna carga fue seleccionada", "EMPTY_SELECTION");

        var ids = request.LoadIds.Distinct().ToList();
        var records = await _dbContext.TripFuelConciliationRecords
            .Where(r => r.CompanyId == request.CompanyId && !r.IsDeleted && ids.Contains(r.Id))
            .ToListAsync(cancellationToken);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        foreach (var r in records)
        {
            r.TripMasterLogId = 0;
            r.AssignmentOrderId = 0;
            r.IsConciliated = false;
            r.Status = "PENDIENTE";
            r.UpdatedAtUtc = DateTime.UtcNow;
            r.UpdatedBy = actor;
        }

        if (records.Count > 0)
            await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success("Las cargas se desligaron de la bitácora correctamente.");
    }

    public async Task<Result<string>> HideOrDeleteFuelLoadsLegacyAsync(
        BatchFuelLoadsActionLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<string>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");
        if (request.LoadIds is null || request.LoadIds.Count == 0)
            return Result<string>.Failure("Ninguna carga fue seleccionada", "EMPTY_SELECTION");

        var ids = request.LoadIds.Distinct().ToList();
        var records = await _dbContext.TripFuelConciliationRecords
            .Where(r => r.CompanyId == request.CompanyId && !r.IsDeleted && ids.Contains(r.Id))
            .ToListAsync(cancellationToken);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        foreach (var r in records)
        {
            if (request.HideOnly)
            {
                r.Status = "OCULTA";
                r.UpdatedAtUtc = now;
                r.UpdatedBy = actor;
            }
            else
            {
                r.Status = "ELIMINADO";
                r.IsDeleted = true;
                r.DeletedAtUtc = now;
                r.DeletedBy = actor;
            }
        }

        if (records.Count > 0)
            await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success(request.HideOnly ? "Cargas ocultadas correctamente." : "Las cargas se eliminaron correctamente.");
    }

    public async Task<Result<IReadOnlyList<CustomerOrderTripCandidateLegacyDto>>> QueryCustomerOrdersForTripLinkLegacyAsync(
        int companyId,
        int? customerOrderId = null,
        string? customerSearch = null,
        bool showAlreadyLinked = false,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<CustomerOrderTripCandidateLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.TripCustomerOrderLinks
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && !l.IsDeleted);

        query = showAlreadyLinked
            ? query.Where(l => l.TripMasterLogId > 0)
            : query.Where(l => l.TripMasterLogId <= 0);

        if (customerOrderId.HasValue && customerOrderId.Value > 0)
            query = query.Where(l => l.CustomerOrderId == customerOrderId.Value);
        if (!string.IsNullOrWhiteSpace(customerSearch))
        {
            var term = customerSearch.Trim().ToUpperInvariant();
            query = query.Where(l => l.CustomerName.ToUpper().Contains(term) || l.DistributorCode.ToUpper().Contains(term));
        }

        var list = await query
            .OrderBy(l => l.DeliverySequence)
            .Select(l => MapOrderLinkDtoLegacy(l))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<CustomerOrderTripCandidateLegacyDto>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<CustomerOrderTripCandidateLegacyDto>>> LinkCustomerOrdersToTripLegacyAsync(
        BatchLinkCustomerOrdersTripLegacyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<IReadOnlyList<CustomerOrderTripCandidateLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");
        if (request.TripMasterLogId <= 0)
            return Result<IReadOnlyList<CustomerOrderTripCandidateLegacyDto>>.Failure("Favor de seleccionar una bitacora", "MISSING_TRIP");
        if (request.OrderLinkIds is null || request.OrderLinkIds.Count == 0)
            return Result<IReadOnlyList<CustomerOrderTripCandidateLegacyDto>>.Failure("Ocurrió un error al relacionar, seleccione pedidos.", "EMPTY_SELECTION");

        var ids = request.OrderLinkIds.Distinct().ToList();
        var links = await _dbContext.TripCustomerOrderLinks
            .Where(l => l.CompanyId == request.CompanyId && !l.IsDeleted && ids.Contains(l.Id))
            .ToListAsync(cancellationToken);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;
        foreach (var l in links)
        {
            l.TripMasterLogId = request.TripMasterLogId;
            l.AssignmentOrderId = request.AssignmentOrderId;
            l.DeliveryStatus = "EN_BITACORA";
            l.UpdatedAtUtc = now;
            l.UpdatedBy = actor;
        }

        if (links.Count > 0)
            await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<IReadOnlyList<CustomerOrderTripCandidateLegacyDto>>.Success(links.Select(MapOrderLinkDtoLegacy).ToList());
    }

    public async Task<Result<string>> UnlinkCustomerOrderFromTripLegacyAsync(
        int companyId,
        int orderLinkId,
        string? user = null,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0 || orderLinkId <= 0)
            return Result<string>.Failure("CompanyId y OrderLinkId son obligatorios.", "VALIDATION_ERROR");

        var link = await _dbContext.TripCustomerOrderLinks
            .FirstOrDefaultAsync(l => l.Id == orderLinkId && l.CompanyId == companyId && !l.IsDeleted, cancellationToken);
        if (link is null)
            return Result<string>.Failure("Relación pedido-bitácora no encontrada.", "NOT_FOUND");

        link.TripMasterLogId = 0;
        link.AssignmentOrderId = 0;
        link.DeliveryStatus = "PROGRAMADO";
        link.UpdatedAtUtc = DateTime.UtcNow;
        link.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<string>.Success("Pedido desvinculado de la bitácora correctamente.");
    }

    private static FuelLoadBitacoraBrowseItemLegacyDto MapFuelLoadDto(TripFuelConciliationRecord r) => new(
        r.Id, r.CompanyId, r.TripMasterLogId, r.AssignmentOrderId, r.FuelVoucherFolio,
        r.GasStationName, r.FuelDateUtc, r.Liters, r.TotalAmount, r.IsConciliated, r.Status);

    private static CustomerOrderTripCandidateLegacyDto MapOrderLinkDtoLegacy(TripCustomerOrderLink l) => new(
        l.Id, l.CompanyId, l.TripMasterLogId, l.AssignmentOrderId, l.CustomerOrderId,
        l.CustomerName, l.DistributorCode, l.DeliveryStatus, l.TripMasterLogId > 0);
}
