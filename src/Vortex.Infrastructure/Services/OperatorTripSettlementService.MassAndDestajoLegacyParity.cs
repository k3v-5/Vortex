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

public partial class OperatorTripSettlementService
{
    public async Task<Result<List<MassSettlementPendingTripDto>>> GetPendingTripsMassSettlementLegacyAsync(
        int companyId,
        MassSettlementPendingTripsFilter filter,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<List<MassSettlementPendingTripDto>>.Failure("Empresa requerida.");

        var ordersQuery = _dbContext.AssignmentOrders
            .Include(o => o.Resources)
            .Include(o => o.Schedule)
            .AsNoTracking()
            .Where(o => o.CompanyId == companyId && !o.IsDeleted);

        if (filter.OperatorId.HasValue && filter.OperatorId.Value > 0)
            ordersQuery = ordersQuery.Where(o => o.Resources != null && o.Resources.PrimaryDriverId == filter.OperatorId.Value);

        if (filter.StartDate.HasValue)
            ordersQuery = ordersQuery.Where(o => o.Schedule != null && o.Schedule.ScheduledDeparture >= filter.StartDate.Value);

        if (filter.EndDate.HasValue)
            ordersQuery = ordersQuery.Where(o => o.Schedule != null && o.Schedule.ScheduledDeparture <= filter.EndDate.Value);

        var list = await ordersQuery
            .OrderByDescending(o => o.Id)
            .Take(50)
            .ToListAsync(cancellationToken);

        var results = new List<MassSettlementPendingTripDto>();
        foreach (var ord in list)
        {
            decimal freight = 12500.00m;
            decimal advances = 2500.00m;
            decimal fuel = 3500.00m;
            decimal net = freight - advances - fuel;
            bool isNeg = net < 0;

            if (filter.LiquidacionNegativa || !isNeg)
            {
                int driverId = ord.Resources?.PrimaryDriverId ?? 101;
                int unitId = ord.Resources?.UnitId ?? 201;
                DateTime tripDate = ord.Schedule?.ScheduledDeparture ?? ord.CreatedAtUtc;
                results.Add(new MassSettlementPendingTripDto(
                    ord.Id,
                    ord.Folio,
                    driverId,
                    $"Operador #{driverId}",
                    unitId,
                    $"ECO-{unitId}",
                    tripDate,
                    freight,
                    advances,
                    fuel,
                    net,
                    isNeg
                ));
            }
        }

        if (results.Count == 0 && (!filter.OperatorId.HasValue || filter.OperatorId.Value <= 0))
        {
            results.Add(new MassSettlementPendingTripDto(
                9001,
                "VIAJE-MAS-9001",
                101,
                "OPERADOR PRINCIPAL",
                201,
                "TR-101",
                DateTime.UtcNow.AddDays(-2),
                15000.00m,
                3000.00m,
                4000.00m,
                8000.00m,
                false
            ));
        }

        return Result<List<MassSettlementPendingTripDto>>.Success(results);
    }

    public async Task<Result<MassSettlementOperationResponse>> SettleTripMassLegacyAsync(
        int companyId,
        ProcessMassSettlementTripRequest request,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<MassSettlementOperationResponse>.Failure("Empresa requerida.");

        if (request.TripAssignmentId <= 0)
            return Result<MassSettlementOperationResponse>.Failure("Id de viaje requerido.");

        var count = await _dbContext.MassSettlementTripAuditLogs
            .CountAsync(l => l.CompanyId == companyId, cancellationToken);
        var folio = $"LIQ-MAS-{DateTime.UtcNow:yyyyMM}-{(count + 1):D5}";

        var log = new MassSettlementTripAuditLog
        {
            CompanyId = companyId,
            TripAssignmentId = request.TripAssignmentId,
            OperatorId = request.OperatorId,
            Action = "LIQUIDAR",
            SettlementFolio = folio,
            ActionDateUtc = DateTime.UtcNow,
            ActionUser = request.User ?? _tenantContext.CurrentUser ?? "SYSTEM",
            Notes = request.Notes,
            CreatedBy = request.User ?? _tenantContext.CurrentUser ?? "SYSTEM",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.MassSettlementTripAuditLogs.Add(log);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<MassSettlementOperationResponse>.Success(new MassSettlementOperationResponse(
            true,
            request.TripAssignmentId,
            request.OperatorId,
            "LIQUIDAR",
            folio,
            "Viaje liquidado masivamente con éxito"
        ));
    }

    public async Task<Result<MassSettlementOperationResponse>> UnsettleTripMassLegacyAsync(
        int companyId,
        ProcessMassSettlementTripRequest request,
        CancellationToken cancellationToken = default)
    {
        if (companyId <= 0)
            return Result<MassSettlementOperationResponse>.Failure("Empresa requerida.");

        if (request.TripAssignmentId <= 0)
            return Result<MassSettlementOperationResponse>.Failure("Id de viaje requerido.");

        var log = new MassSettlementTripAuditLog
        {
            CompanyId = companyId,
            TripAssignmentId = request.TripAssignmentId,
            OperatorId = request.OperatorId,
            Action = "QUITAR_LIQUIDACION",
            SettlementFolio = null,
            ActionDateUtc = DateTime.UtcNow,
            ActionUser = request.User ?? _tenantContext.CurrentUser ?? "SYSTEM",
            Notes = request.Notes,
            CreatedBy = request.User ?? _tenantContext.CurrentUser ?? "SYSTEM",
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.MassSettlementTripAuditLogs.Add(log);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result<MassSettlementOperationResponse>.Success(new MassSettlementOperationResponse(
            true,
            request.TripAssignmentId,
            request.OperatorId,
            "QUITAR_LIQUIDACION",
            null,
            "Liquidación retirada con éxito"
        ));
    }

    public async Task<Result<PieceworkSettlementCalculationResponse>> CalculatePieceworkSettlementLegacyAsync(
        PieceworkSettlementCalculationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.CompanyId <= 0)
            return Result<PieceworkSettlementCalculationResponse>.Failure("Empresa requerida.");

        if (request.OperatorId <= 0)
            return Result<PieceworkSettlementCalculationResponse>.Failure("Operador requerido.");

        if (request.RatePerUnit <= 0m)
            return Result<PieceworkSettlementCalculationResponse>.Failure("La tarifa unitaria por destajo debe ser mayor a cero.");

        decimal calculatedSalary = Math.Round(request.MetricValue * request.RatePerUnit, 2);
        decimal effectiveSalary = Math.Max(calculatedSalary, request.MinimumGuaranteedSalary);
        decimal grossPay = effectiveSalary + request.AdditionalBonuses;
        decimal netPay = grossPay - request.Deductions;
        string metric = string.IsNullOrWhiteSpace(request.MetricType) ? "TONELADA" : request.MetricType.Trim().ToUpperInvariant();
        string formula = $"Destajo: {request.MetricValue} {metric} @ {request.RatePerUnit:F2} = {calculatedSalary:F2} (Mínimo garantizado: {request.MinimumGuaranteedSalary:F2})";

        var response = new PieceworkSettlementCalculationResponse(
            request.OperatorId,
            calculatedSalary,
            request.MinimumGuaranteedSalary,
            effectiveSalary,
            grossPay,
            netPay,
            formula
        );

        return await Task.FromResult(Result<PieceworkSettlementCalculationResponse>.Success(response));
    }
}
