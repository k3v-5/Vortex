using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

/// <summary>
/// Paridad 1:1 para <c>abcSeguimientoMovimientosPatio.aspx.cs</c>
/// (<c>stp_origenMovPatio</c>, <c>stp_DestinoMovPatio</c>, <c>stp_Select_TipoViaje_v1</c>,
/// <c>stp_OrigenDestinoMovPatio_Coords_Select_v1</c>, <c>stp_SeguimientoMovimientosPatio_select_v2</c>,
/// <c>stp_SeguimientoMovimientosPatioHistorico_select_v1</c>, <c>stp_SeguimientoMovimientoPatio_insert_v3</c>,
/// <c>stp_SeguimientoMovimientoPatio_delete_v1</c>).
/// </summary>
public partial class TerminalYardControlService
{
    public async Task<Result<YardTrackingCatalogsLegacyDto>> GetYardTrackingCatalogsLegacyAsync(
        int companyId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<YardTrackingCatalogsLegacyDto>.Failure("Empresa requerida.");

        var locations = await _context.YardOriginDestinationLegacyRecords
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && !l.IsDeleted && l.Status != "ELIMINADO")
            .OrderBy(l => l.Name)
            .Select(l => new YardLocationOptionDto(l.Id, l.Name, l.IsOrigin, l.IsDestination, l.Latitude, l.Longitude))
            .ToListAsync(ct);

        var tripTypes = await _context.ContainerLegacyCatalogEntries
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId && !t.IsDeleted && t.IsActive && t.CatalogType == "TRIP_TYPE")
            .OrderBy(t => t.DisplayOrder)
            .ThenBy(t => t.Name)
            .Select(t => new YardTripTypeOptionDto(t.Id, t.Code, t.Name))
            .ToListAsync(ct);

        var expenseTypes = await _context.YardMovementExpenseTypes
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted && e.Status == "ACTIVO")
            .OrderBy(e => e.ExpenseName)
            .Select(e => new YardExpenseTypeOptionDto(e.Id, e.YardExpenseCode, e.ExpenseName, e.DefaultTariffAmount))
            .ToListAsync(ct);

        return Result<YardTrackingCatalogsLegacyDto>.Success(
            new YardTrackingCatalogsLegacyDto(locations, tripTypes, expenseTypes));
    }

    public async Task<Result<YardRouteCoordinatesLegacyDto>> GetLocationCoordinatesLegacyAsync(
        int companyId,
        int originId,
        int destinationId,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<YardRouteCoordinatesLegacyDto>.Failure("Empresa requerida.");

        var ids = new[] { originId, destinationId }.Where(x => x > 0).Distinct().ToList();
        var map = await _context.YardOriginDestinationLegacyRecords
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && !l.IsDeleted && ids.Contains(l.Id))
            .ToDictionaryAsync(l => l.Id, ct);

        map.TryGetValue(originId, out var origin);
        map.TryGetValue(destinationId, out var dest);

        return Result<YardRouteCoordinatesLegacyDto>.Success(
            new YardRouteCoordinatesLegacyDto(origin?.Latitude, origin?.Longitude, dest?.Latitude, dest?.Longitude));
    }

    public async Task<Result<IReadOnlyList<TerminalYardMovementTrackingLegacyDto>>> ListYardMovementTrackingsLegacyAsync(
        int companyId,
        bool historic = false,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<TerminalYardMovementTrackingLegacyDto>>.Failure("Empresa requerida.");

        var query = _context.TerminalYardSpottingMovements
            .AsNoTracking()
            .Where(m => m.CompanyId == companyId && !m.IsDeleted);

        if (!historic)
            query = query.Where(m => m.Status != TerminalMovementStatus.Cancelled && m.Status != TerminalMovementStatus.Completed);

        var movements = await query.OrderByDescending(m => m.Id).ToListAsync(ct);
        var dtos = await BuildTrackingDtosAsync(companyId, movements, ct);
        return Result<IReadOnlyList<TerminalYardMovementTrackingLegacyDto>>.Success(dtos);
    }

    public async Task<Result<TerminalYardMovementTrackingLegacyDto>> GetYardMovementTrackingByIdLegacyAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<TerminalYardMovementTrackingLegacyDto>.Failure("Empresa requerida.");

        var movement = await _context.TerminalYardSpottingMovements
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id && m.CompanyId == companyId && !m.IsDeleted, ct);

        if (movement is null)
            return Result<TerminalYardMovementTrackingLegacyDto>.Failure($"Movimiento de patio #{id} no encontrado.");

        var list = await BuildTrackingDtosAsync(companyId, [movement], ct);
        return Result<TerminalYardMovementTrackingLegacyDto>.Success(list[0]);
    }

    public async Task<Result<(string Message, TerminalYardMovementTrackingLegacyDto Data)>> SaveYardMovementTrackingLegacyAsync(
        int companyId,
        SaveYardMovementTrackingLegacyRequest request,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<(string, TerminalYardMovementTrackingLegacyDto)>.Failure("Empresa requerida.");

        if (string.IsNullOrWhiteSpace(request.HostlerOperatorName) || string.IsNullOrWhiteSpace(request.EconomicUnit))
            return Result<(string, TerminalYardMovementTrackingLegacyDto)>.Failure("¡Faltan datos, favor de verificar!");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        var movementDate = request.MovementDateUtc.HasValue && request.MovementDateUtc.Value != default
            ? request.MovementDateUtc.Value
            : now;

        var facilityId = await ResolveYardFacilityIdAsync(companyId, request.YardFacilityId, normalizedUser, ct);
        var (originName, destName) = await ResolveOriginDestNamesAsync(companyId, request.OriginLocationId, request.DestinationLocationId, ct);

        TerminalYardSpottingMovement? movement;
        if (request.Id > 0)
        {
            movement = await _context.TerminalYardSpottingMovements
                .FirstOrDefaultAsync(m => m.Id == request.Id && m.CompanyId == companyId && !m.IsDeleted, ct);
            if (movement is null)
                return Result<(string, TerminalYardMovementTrackingLegacyDto)>.Failure($"Movimiento de patio #{request.Id} no encontrado.");
        }
        else
        {
            movement = new TerminalYardSpottingMovement
            {
                CompanyId = companyId,
                YardFacilityId = facilityId,
                Folio = $"SP-{now:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..24],
                MovementType = TerminalMovementType.Repositioning,
                Status = TerminalMovementStatus.InProgress,
                RequestedAtUtc = now,
                CreatedBy = normalizedUser,
                CreatedAtUtc = now
            };
            _context.TerminalYardSpottingMovements.Add(movement);
        }

        movement.UnitOrTrailerIdentifier = request.EconomicUnit.Trim().ToUpperInvariant();
        movement.HostlerOperatorName = request.HostlerOperatorName.Trim();
        movement.SpotterTruckUnitNumber = string.IsNullOrWhiteSpace(request.SpotterTruckUnitNumber)
            ? request.EconomicUnit.Trim().ToUpperInvariant()
            : request.SpotterTruckUnitNumber.Trim().ToUpperInvariant();
        movement.StartedAtUtc ??= movementDate;
        movement.Observations = request.Observations?.Trim();
        movement.UpdatedBy = normalizedUser;
        movement.UpdatedAtUtc = now;

        await _context.SaveChangesAsync(ct);

        var ext = await _context.TerminalYardSpottingLegacyExtensions
            .FirstOrDefaultAsync(e => e.SpottingMovementId == movement.Id && e.CompanyId == companyId && !e.IsDeleted, ct);

        if (ext is null)
        {
            ext = new TerminalYardSpottingLegacyExtension
            {
                CompanyId = companyId,
                SpottingMovementId = movement.Id,
                CreatedAtUtc = now,
                CreatedBy = normalizedUser
            };
            _context.TerminalYardSpottingLegacyExtensions.Add(ext);
        }
        else
        {
            ext.UpdatedAtUtc = now;
            ext.UpdatedBy = normalizedUser;
        }

        ext.OriginLocationId = request.OriginLocationId is > 0 ? request.OriginLocationId : null;
        ext.OriginName = originName;
        ext.DestinationLocationId = request.DestinationLocationId is > 0 ? request.DestinationLocationId : null;
        ext.DestinationName = destName;
        ext.TripTypeCode = request.TripTypeCode?.Trim().ToUpperInvariant() ?? string.Empty;
        ext.TripTypeName = request.TripTypeName?.Trim() ?? ext.TripTypeCode;
        ext.MovementDateUtc = movementDate;
        ext.EconomicUnit = movement.UnitOrTrailerIdentifier;
        ext.LegacyStatus = "ACTIVO";

        await _context.SaveChangesAsync(ct);

        var dtos = await BuildTrackingDtosAsync(companyId, [movement], ct);
        return Result<(string, TerminalYardMovementTrackingLegacyDto)>.Success(("¡Registro guardado correctamente!", dtos[0]));
    }

    public async Task<Result<string>> DeleteYardMovementTrackingLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var movement = await _context.TerminalYardSpottingMovements
            .FirstOrDefaultAsync(m => m.Id == id && m.CompanyId == companyId && !m.IsDeleted, ct);
        if (movement is null)
            return Result<string>.Failure($"Movimiento de patio #{id} no encontrado.");

        var normalizedUser = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;

        movement.Status = TerminalMovementStatus.Cancelled;
        movement.IsDeleted = true;
        movement.DeletedAtUtc = now;
        movement.DeletedBy = normalizedUser;
        movement.UpdatedAtUtc = now;
        movement.UpdatedBy = normalizedUser;

        var ext = await _context.TerminalYardSpottingLegacyExtensions
            .FirstOrDefaultAsync(e => e.SpottingMovementId == id && e.CompanyId == companyId && !e.IsDeleted, ct);
        if (ext is not null)
        {
            ext.LegacyStatus = "ELIMINADO";
            ext.IsDeleted = true;
            ext.DeletedAtUtc = now;
            ext.DeletedBy = normalizedUser;
        }

        var orders = await _context.TerminalYardMovementOrderLinks
            .Where(o => o.SpottingMovementId == id && o.CompanyId == companyId && !o.IsDeleted)
            .ToListAsync(ct);
        foreach (var order in orders)
        {
            order.Status = "ELIMINADO";
            order.IsDeleted = true;
            order.DeletedAtUtc = now;
            order.DeletedBy = normalizedUser;
        }

        var expenses = await _context.TerminalYardOperationExpenses
            .Where(x => x.YardSpottingMovementId == id && x.CompanyId == companyId && !x.IsDeleted)
            .ToListAsync(ct);
        foreach (var expense in expenses)
        {
            expense.IsDeleted = true;
            expense.DeletedAtUtc = now;
            expense.DeletedBy = normalizedUser;
        }

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success($"¡El registro <b>{id}</b> fue Eliminado!.");
    }

    private async Task<int> ResolveYardFacilityIdAsync(int companyId, int requestedFacilityId, string user, CancellationToken ct)
    {
        if (requestedFacilityId > 0)
        {
            var exists = await _context.TerminalYardFacilities
                .AsNoTracking()
                .AnyAsync(f => f.Id == requestedFacilityId && f.CompanyId == companyId && !f.IsDeleted, ct);
            if (exists)
                return requestedFacilityId;
        }

        var existingId = await _context.TerminalYardFacilities
            .AsNoTracking()
            .Where(f => f.CompanyId == companyId && !f.IsDeleted)
            .OrderBy(f => f.Id)
            .Select(f => f.Id)
            .FirstOrDefaultAsync(ct);

        if (existingId > 0)
            return existingId;

        var facility = new TerminalYardFacility
        {
            CompanyId = companyId,
            Code = $"PAT-{companyId:D3}",
            Name = "Patio Principal",
            LocationAddress = "Terminal Principal",
            TotalSpotsCapacity = 50,
            IsActive = true,
            OperatingHours = "24/7",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };
        _context.TerminalYardFacilities.Add(facility);
        await _context.SaveChangesAsync(ct);
        return facility.Id;
    }

    private async Task<(string OriginName, string DestName)> ResolveOriginDestNamesAsync(
        int companyId,
        int? originId,
        int? destinationId,
        CancellationToken ct)
    {
        var ids = new[] { originId ?? 0, destinationId ?? 0 }.Where(x => x > 0).Distinct().ToList();
        if (ids.Count == 0)
            return (string.Empty, string.Empty);

        var map = await _context.YardOriginDestinationLegacyRecords
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId && !l.IsDeleted && ids.Contains(l.Id))
            .ToDictionaryAsync(l => l.Id, l => l.Name, ct);

        var originName = originId is > 0 && map.TryGetValue(originId.Value, out var o) ? o : string.Empty;
        var destName = destinationId is > 0 && map.TryGetValue(destinationId.Value, out var d) ? d : string.Empty;
        return (originName, destName);
    }

    private async Task<List<TerminalYardMovementTrackingLegacyDto>> BuildTrackingDtosAsync(
        int companyId,
        List<TerminalYardSpottingMovement> movements,
        CancellationToken ct)
    {
        if (movements.Count == 0)
            return [];

        var ids = movements.Select(m => m.Id).ToList();

        var extensions = await _context.TerminalYardSpottingLegacyExtensions
            .AsNoTracking()
            .Where(e => e.CompanyId == companyId && !e.IsDeleted && ids.Contains(e.SpottingMovementId))
            .ToDictionaryAsync(e => e.SpottingMovementId, ct);

        var orders = await _context.TerminalYardMovementOrderLinks
            .AsNoTracking()
            .Where(o => o.CompanyId == companyId && !o.IsDeleted && o.Status == "ACTIVO" && ids.Contains(o.SpottingMovementId))
            .OrderBy(o => o.Id)
            .ToListAsync(ct);

        var expenses = await _context.TerminalYardOperationExpenses
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId && !x.IsDeleted && ids.Contains(x.YardSpottingMovementId))
            .OrderBy(x => x.Id)
            .ToListAsync(ct);

        var ordersByMov = orders.GroupBy(o => o.SpottingMovementId).ToDictionary(g => g.Key, g => g.ToList());
        var expensesByMov = expenses.GroupBy(x => x.YardSpottingMovementId).ToDictionary(g => g.Key, g => g.ToList());

        return movements.Select(m =>
        {
            extensions.TryGetValue(m.Id, out var ext);
            var movOrders = ordersByMov.TryGetValue(m.Id, out var ol)
                ? ol.Select(o => new TerminalYardMovementOrderLinkDto(o.Id, o.SpottingMovementId, o.OrderId, o.OrderFolio, o.ContainerNumber, o.Status)).ToList()
                : [];
            var movExpenses = expensesByMov.TryGetValue(m.Id, out var el)
                ? el.Select(x => new TerminalYardMovementExpenseItemLegacyDto(x.Id, x.YardSpottingMovementId, x.ExpenseType, x.Amount, x.Currency, x.AuthorizedBy, x.ReceiptOrTicketNumber, x.ExpenseDescription, x.CreatedAtUtc)).ToList()
                : [];

            return new TerminalYardMovementTrackingLegacyDto(
                m.Id,
                m.CompanyId,
                m.YardFacilityId,
                m.Folio,
                m.HostlerOperatorName,
                ext?.EconomicUnit ?? m.UnitOrTrailerIdentifier,
                m.SpotterTruckUnitNumber,
                ext?.OriginLocationId,
                ext?.OriginName ?? string.Empty,
                ext?.DestinationLocationId,
                ext?.DestinationName ?? string.Empty,
                ext?.TripTypeCode ?? string.Empty,
                ext?.TripTypeName ?? string.Empty,
                ext?.MovementDateUtc ?? m.RequestedAtUtc,
                m.Observations ?? string.Empty,
                ext?.LegacyStatus ?? m.Status.ToString().ToUpperInvariant(),
                movOrders,
                movExpenses);
        }).ToList();
    }
}
