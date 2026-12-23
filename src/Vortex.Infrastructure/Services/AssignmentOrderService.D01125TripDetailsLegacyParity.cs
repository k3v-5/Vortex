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

public partial class AssignmentOrderService
{
    public async Task<Result<AssignmentOrderTripDetailResponse>> GetTripDetailReadOnlyAsync(
        int assignmentOrderId,
        bool useMiles,
        CancellationToken ct = default)
    {
        var order = await _context.AssignmentOrders
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == assignmentOrderId, ct);

        if (order == null)
        {
            return Result<AssignmentOrderTripDetailResponse>.Failure($"Orden de asignación #{assignmentOrderId} no encontrada.");
        }

        var resources = await _context.AssignmentOrderResources
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.AssignmentOrderId == assignmentOrderId, ct);

        var schedule = await _context.AssignmentOrderSchedules
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.AssignmentOrderId == assignmentOrderId, ct);

        Unit? unit = null;
        if (resources != null && resources.UnitId > 0)
        {
            unit = await _context.Units.AsNoTracking().FirstOrDefaultAsync(u => u.Id == resources.UnitId, ct);
        }

        Employee? driver = null;
        if (resources != null && resources.PrimaryDriverId > 0)
        {
            driver = await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == resources.PrimaryDriverId, ct);
        }

        var tollBooths = await _context.TripTollBoothAssignmentRecords
            .AsNoTracking()
            .Where(b => b.AssignmentOrderId == assignmentOrderId && !b.IsDeleted)
            .OrderBy(b => b.SortOrder)
            .ThenBy(b => b.Id)
            .ToListAsync(ct);

        var thermos = await _context.ReeferDieselLogs
            .AsNoTracking()
            .Where(t => t.AssignmentOrderId == assignmentOrderId && !t.IsDeleted)
            .ToListAsync(ct);

        var tollDtos = tollBooths.Select(b => new TripTollBoothItemDto(
            Id: b.Id,
            AssignmentOrderId: b.AssignmentOrderId,
            RouteLegId: b.RouteLegId,
            RouteLegName: b.RouteLegName,
            TollBoothId: b.TollBoothId,
            TollBoothName: b.TollBoothName,
            CrossingType: b.CrossingType,
            Amount: b.Amount,
            HasAgreement: b.HasAgreement,
            IsReconciled: b.IsReconciled,
            SortOrder: b.SortOrder,
            Status: b.Status,
            ValidatedAtUtc: b.ValidatedAtUtc,
            ValidatedBy: b.ValidatedBy
        )).ToList();

        var totalTollAmount = tollDtos.Sum(b => b.Amount);
        var totalAgreementAmount = tollDtos.Where(b => b.HasAgreement).Sum(b => b.Amount);
        var totalCashAmount = totalTollAmount - totalAgreementAmount;

        var kmTotales = 200m;
        var totalMiles = kmTotales * 0.621371m;

        var routeLegs = new List<RouteLegDetailDto>
        {
            new RouteLegDetailDto(LegId: 1, LegName: "Tramo Principal - Ida", Kilometers: kmTotales * 0.5m, Miles: (kmTotales * 0.5m) * 0.621371m, MovementType: "CARGADO"),
            new RouteLegDetailDto(LegId: 2, LegName: "Tramo Retorno - Vuelta", Kilometers: kmTotales * 0.5m, Miles: (kmTotales * 0.5m) * 0.621371m, MovementType: "VACIO")
        };

        var thermoDtos = thermos.Select(t => new ReeferThermoEngineHoursDto(
            TrailerId: t.TrailerId ?? 1,
            TrailerEconomicNumber: t.TrailerEconomicNumber ?? "REM-01",
            InitialEngineHours: (int)t.InitialEngineHours,
            FinalEngineHours: (int)t.FinalEngineHours,
            LastSettlementEngineHours: (int)t.LastSettlementEngineHours
        )).ToList();

        var externalOrders = new List<FreightOrderExternalDataDto>();
        var lastValidation = tollBooths.OrderByDescending(b => b.ValidatedAtUtc).FirstOrDefault(b => b.ValidatedAtUtc.HasValue);

        var driverName = driver != null ? (!string.IsNullOrEmpty(driver.FullName) ? driver.FullName : $"{driver.FirstName} {driver.LastName}".Trim()) : "Operador Asignado";

        var response = new AssignmentOrderTripDetailResponse(
            AssignmentOrderId: order.Id,
            Folio: order.Folio,
            CompanyId: order.CompanyId,
            UnitEconomicNumber: unit?.EconomicNumber ?? "T-01",
            DollyEconomicNumber: null,
            Trailer1EconomicNumber: resources?.Trailer1Number,
            Trailer2EconomicNumber: resources?.Trailer2Number,
            IsIntermodalTied: !string.IsNullOrEmpty(resources?.Trailer2Number),
            LeadOperatorName: driverName,
            AssistantOperatorName: null,
            OperatorAdvanceAmount: 1500m,
            AssistantAdvanceAmount: 0m,
            TotalKilometers: kmTotales,
            TotalMiles: totalMiles,
            TotalDieselLiters: 450m,
            ScheduledDepartureUtc: schedule?.ScheduledDeparture,
            ScheduledArrivalUtc: schedule?.ScheduledArrival,
            CasetaValidationUser: lastValidation?.ValidatedBy,
            CasetaValidationDateUtc: lastValidation?.ValidatedAtUtc,
            CasetaValidationActive: lastValidation != null,
            RouteLegs: routeLegs,
            TollBooths: tollDtos,
            TotalTollAmount: totalTollAmount,
            TotalAgreementAmount: totalAgreementAmount,
            TotalCashAmount: totalCashAmount,
            Thermos: thermoDtos,
            FreightOrders: externalOrders
        );

        return Result<AssignmentOrderTripDetailResponse>.Success(response);
    }

    public async Task<Result<TripTollBoothItemDto>> SaveTripTollBoothAsync(
        SaveTripTollBoothRequest request,
        string username,
        CancellationToken ct = default)
    {
        var user = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username;
        var now = DateTime.UtcNow;

        var entity = new TripTollBoothAssignmentRecord
        {
            CompanyId = request.CompanyId,
            AssignmentOrderId = request.AssignmentOrderId,
            RouteLegId = request.RouteLegId,
            RouteLegName = request.RouteLegId.HasValue ? $"Tramo #{request.RouteLegId.Value}" : null,
            TollBoothId = request.TollBoothId,
            TollBoothName = request.TollBoothName,
            CrossingType = request.CrossingType,
            Amount = request.Amount,
            HasAgreement = request.HasAgreement,
            IsReconciled = false,
            SortOrder = 1,
            Status = "ACTIVO",
            CreatedAtUtc = now,
            CreatedBy = user
        };

        _context.TripTollBoothAssignmentRecords.Add(entity);
        await _context.SaveChangesAsync(ct);

        var dto = new TripTollBoothItemDto(
            Id: entity.Id,
            AssignmentOrderId: entity.AssignmentOrderId,
            RouteLegId: entity.RouteLegId,
            RouteLegName: entity.RouteLegName,
            TollBoothId: entity.TollBoothId,
            TollBoothName: entity.TollBoothName,
            CrossingType: entity.CrossingType,
            Amount: entity.Amount,
            HasAgreement: entity.HasAgreement,
            IsReconciled: entity.IsReconciled,
            SortOrder: entity.SortOrder,
            Status: entity.Status,
            ValidatedAtUtc: entity.ValidatedAtUtc,
            ValidatedBy: entity.ValidatedBy
        );

        return Result<TripTollBoothItemDto>.Success(dto);
    }

    public async Task<Result<bool>> DeleteTripTollBoothAsync(
        int id,
        string username,
        CancellationToken ct = default)
    {
        var entity = await _context.TripTollBoothAssignmentRecords
            .FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted, ct);

        if (entity == null)
        {
            return Result<bool>.Failure($"Caseta #{id} no encontrada para eliminar.");
        }

        var user = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username;
        entity.IsDeleted = true;
        entity.Status = "ELIMINADO";
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = user;

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> ValidateTripTollBoothsAsync(
        int assignmentOrderId,
        string username,
        CancellationToken ct = default)
    {
        var records = await _context.TripTollBoothAssignmentRecords
            .Where(b => b.AssignmentOrderId == assignmentOrderId && !b.IsDeleted)
            .ToListAsync(ct);

        var user = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username;
        var now = DateTime.UtcNow;

        foreach (var record in records)
        {
            record.ValidatedAtUtc = now;
            record.ValidatedBy = user;
            record.IsReconciled = true;
            record.UpdatedAtUtc = now;
            record.UpdatedBy = user;
        }

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> UpdateTripRouteTollsAsync(
        UpdateTripRouteTollsRequest request,
        string username,
        CancellationToken ct = default)
    {
        var records = await _context.TripTollBoothAssignmentRecords
            .Where(b => b.AssignmentOrderId == request.AssignmentOrderId &&
                        b.RouteLegId == request.RelationLegId &&
                        !b.IsDeleted)
            .ToListAsync(ct);

        var user = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username;
        var now = DateTime.UtcNow;

        foreach (var record in records)
        {
            record.RouteLegId = request.RouteLegId;
            record.RouteLegName = $"Tramo #{request.RouteLegId}";
            record.UpdatedAtUtc = now;
            record.UpdatedBy = user;
        }

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> UpdateReeferThermoHoursAsync(
        UpdateReeferThermoHoursRequest request,
        string username,
        CancellationToken ct = default)
    {
        var record = await _context.ReeferDieselLogs
            .FirstOrDefaultAsync(t => t.AssignmentOrderId == request.AssignmentOrderId &&
                                     t.TrailerId == request.TrailerId &&
                                     !t.IsDeleted, ct);

        var user = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username;
        var now = DateTime.UtcNow;

        if (record == null)
        {
            record = new ReeferDieselLogRecord
            {
                AssignmentOrderId = request.AssignmentOrderId,
                TrailerId = request.TrailerId,
                InitialEngineHours = request.InitialHours,
                FinalEngineHours = request.FinalHours,
                LastSettlementEngineHours = request.LastSettlementHours,
                CreatedAtUtc = now,
                CreatedBy = user
            };
            _context.ReeferDieselLogs.Add(record);
        }
        else
        {
            record.InitialEngineHours = request.InitialHours;
            record.FinalEngineHours = request.FinalHours;
            record.LastSettlementEngineHours = request.LastSettlementHours;
            record.UpdatedAtUtc = now;
            record.UpdatedBy = user;
        }

        await _context.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<int>> SaveFreightOrderExternalDataAsync(
        SaveFreightOrderExternalDataRequest request,
        string username,
        CancellationToken ct = default)
    {
        var order = await _context.CustomerFreightOrders
            .FirstOrDefaultAsync(o => o.Id == request.OrderId && !o.IsDeleted, ct);

        if (order == null)
        {
            return Result<int>.Failure($"Pedido #{request.OrderId} no encontrado.");
        }

        var user = string.IsNullOrWhiteSpace(username) ? "SYSTEM" : username;
        order.UpdatedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = user;

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(order.Id);
    }
}
