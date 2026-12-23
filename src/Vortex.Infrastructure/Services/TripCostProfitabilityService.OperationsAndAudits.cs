using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class TripProfitabilityService
{
    public async Task<Result<IReadOnlyList<TripProfitabilityAnalysisDto>>> GetPendingTariffTripsAsync(int companyId, CancellationToken ct = default)
    {
        var trips = await _dbContext.TripProfitabilities
            .AsNoTracking()
            .Include(t => t.ClosureType)
            .Where(t => t.CompanyId == companyId && t.ClosureStatus == TripOperationalClosureStatus.CompletadoPendienteTarifa)
            .OrderByDescending(t => t.CreatedAtUtc)
            .Select(t => MapToDto(t))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripProfitabilityAnalysisDto>>.Success(trips);
    }

    public async Task<Result<IReadOnlyList<TripProfitabilityAnalysisDto>>> GetAllTripsProfitabilityAsync(int companyId, CancellationToken ct = default)
    {
        var trips = await _dbContext.TripProfitabilities
            .AsNoTracking()
            .Include(t => t.ClosureType)
            .Where(t => t.CompanyId == companyId)
            .OrderByDescending(t => t.CreatedAtUtc)
            .Select(t => MapToDto(t))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripProfitabilityAnalysisDto>>.Success(trips);
    }

    public async Task<Result<TripProfitabilityAnalysisDto>> GetTripProfitabilityByIdAsync(int companyId, int id, CancellationToken ct = default)
    {
        var trip = await _dbContext.TripProfitabilities
            .AsNoTracking()
            .Include(t => t.ClosureType)
            .FirstOrDefaultAsync(t => t.Id == id && t.CompanyId == companyId, ct);

        if (trip == null)
            return Result<TripProfitabilityAnalysisDto>.Failure("El análisis de rentabilidad del viaje no fue encontrado.");

        return Result<TripProfitabilityAnalysisDto>.Success(MapToDto(trip));
    }

    public async Task<Result<TripProfitabilityAnalysisDto>> CalculateAndRegisterTripProfitabilityAsync(
        int companyId, CalculateTripProfitabilityRequestDto request, string user, CancellationToken ct = default)
    {
        var policy = _policyProvider.GetPolicy<ITripProfitabilityPolicy>(companyId);

        if (request.FreightRevenue <= 0 && !policy.AllowClosureWithoutCommercialTariff)
        {
            return Result<TripProfitabilityAnalysisDto>.Failure(
                "La política corporativa estricta prohíbe el registro operativo de viajes sin tarifa comercial pactada mayor a cero.");
        }

        var parametersResult = await GetCostParametersAsync(companyId, ct);
        var costParams = parametersResult.Value;

        var (operatingCost, contributionMargin, marginPct, rating) = policy.CalculateProfitability(
            request.FreightRevenue,
            request.TotalDistanceKm,
            request.DieselFuelCost,
            request.TollCost,
            request.DriverPayrollCost,
            costParams.AdministrativeExpensesPercentage,
            costParams.CostMaintenancePerKm);

        var maintProjected = Math.Round(request.TotalDistanceKm * costParams.CostMaintenancePerKm, 2);
        var adminCost = Math.Round(request.FreightRevenue * (costParams.AdministrativeExpensesPercentage / 100m), 2);
        var costPerKm = request.TotalDistanceKm > 0 ? Math.Round(operatingCost / request.TotalDistanceKm, 2) : 0m;

        var closureStatus = request.FreightRevenue <= 0 
            ? TripOperationalClosureStatus.CompletadoPendienteTarifa 
            : TripOperationalClosureStatus.AbiertoEnRuta;

        var trip = new TripProfitabilityAnalysis
        {
            CompanyId = companyId,
            TripFolio = request.TripFolio.Trim(),
            AssignmentOrderId = request.AssignmentOrderId,
            FreightOrderId = request.FreightOrderId,
            CustomerName = request.CustomerName.Trim(),
            Origin = request.Origin.Trim(),
            Destination = request.Destination.Trim(),
            TractorUnitCode = request.TractorUnitCode.Trim(),
            DriverFullName = request.DriverFullName.Trim(),
            TotalDistanceKm = request.TotalDistanceKm,
            FreightRevenue = request.FreightRevenue,
            DieselFuelCost = request.DieselFuelCost,
            TollCost = request.TollCost,
            DriverPayrollCost = request.DriverPayrollCost,
            MaintenanceProjectedCost = maintProjected,
            AdministrativeExpensesCost = adminCost,
            TotalOperatingCost = operatingCost,
            ContributionMargin = contributionMargin,
            NetProfitMarginPercentage = marginPct,
            CostPerKm = costPerKm,
            ClosureStatus = closureStatus,
            ProfitabilityStatus = rating,
            CreatedBy = user
        };

        _dbContext.TripProfitabilities.Add(trip);

        var auditLog = new TripHistoricalAuditLog
        {
            CompanyId = companyId,
            TripFolio = trip.TripFolio,
            EventType = "CalculoRentabilidad",
            PreviousStatus = "None",
            NewStatus = closureStatus.ToString(),
            Description = $"Cálculo inicial de costos y rentabilidad. Margen: {marginPct:F2}%, Estatus: {rating}",
            TriggeredByUser = user,
            ActionHashSha256 = ComputeSha256($"{trip.TripFolio}|{trip.TotalOperatingCost}|{marginPct}|{DateTime.UtcNow:O}")
        };
        _dbContext.TripHistoricalAuditLogs.Add(auditLog);

        await _dbContext.SaveChangesAsync(ct);
        return Result<TripProfitabilityAnalysisDto>.Success(MapToDto(trip));
    }

    public async Task<Result<TripProfitabilityAnalysisDto>> CreateTripClosureAsync(
        int companyId, RegisterTripClosureRequestDto request, string user, CancellationToken ct = default)
    {
        var trip = await _dbContext.TripProfitabilities
            .Include(t => t.ClosureType)
            .FirstOrDefaultAsync(t => t.Id == request.TripProfitabilityId && t.CompanyId == companyId, ct);

        if (trip == null)
            return Result<TripProfitabilityAnalysisDto>.Failure("El viaje especificado no existe.");

        var policy = _policyProvider.GetPolicy<ITripProfitabilityPolicy>(companyId);

        if (trip.FreightRevenue <= 0 && !policy.AllowClosureWithoutCommercialTariff)
        {
            return Result<TripProfitabilityAnalysisDto>.Failure(
                "No se puede cerrar operativamente el viaje: La política de la empresa exige tarifa comercial autorizada.");
        }

        if (trip.ProfitabilityStatus == TripProfitabilityRating.EnPerdida && policy.RequiresDualAuthorizationForLossTrips && !request.SupervisorAuthorized)
        {
            return Result<TripProfitabilityAnalysisDto>.Failure(
                "El viaje registra pérdida operativa (margen < 5%). La política de la empresa exige autorización ejecutiva dual obligatoria.");
        }

        var closureType = await _dbContext.TripClosureTypes
            .FirstOrDefaultAsync(c => c.Id == request.ClosureTypeId && c.CompanyId == companyId, ct);

        if (closureType == null)
            return Result<TripProfitabilityAnalysisDto>.Failure("El tipo de cierre seleccionado no es válido.");

        if (closureType.RequiresSupervisorApproval && !request.SupervisorAuthorized)
        {
            return Result<TripProfitabilityAnalysisDto>.Failure(
                $"El tipo de cierre '{closureType.Name}' requiere autorización de supervisor para formalizarse.");
        }

        var prevStatus = trip.ClosureStatus.ToString();
        trip.ClosureTypeId = closureType.Id;
        trip.ClosureType = closureType;
        trip.ClosureStatus = TripOperationalClosureStatus.CerradoOperativamente;
        trip.ClosureNotes = request.ClosureNotes;
        trip.ClosingDigitalSignatureSha256 = ComputeSha256(
            $"{trip.TripFolio}|{closureType.Code}|{trip.TotalOperatingCost}|{trip.NetProfitMarginPercentage}|{user}|{DateTime.UtcNow:O}");
        trip.UpdatedAtUtc = DateTime.UtcNow;
        trip.UpdatedBy = user;

        var auditLog = new TripHistoricalAuditLog
        {
            CompanyId = companyId,
            TripFolio = trip.TripFolio,
            EventType = "CierreOperativo",
            PreviousStatus = prevStatus,
            NewStatus = trip.ClosureStatus.ToString(),
            Description = $"Cierre operativo formalizado con motivo '{closureType.Name}'. Notas: {request.ClosureNotes}",
            TriggeredByUser = user,
            ActionHashSha256 = trip.ClosingDigitalSignatureSha256
        };
        _dbContext.TripHistoricalAuditLogs.Add(auditLog);

        await _dbContext.SaveChangesAsync(ct);
        return Result<TripProfitabilityAnalysisDto>.Success(MapToDto(trip));
    }

    public async Task<Result<TripProfitabilityAnalysisDto>> AuditTripFinancialsAsync(
        int companyId, AuditTripFinancialsRequestDto request, string user, CancellationToken ct = default)
    {
        var trip = await _dbContext.TripProfitabilities
            .Include(t => t.ClosureType)
            .FirstOrDefaultAsync(t => t.Id == request.TripProfitabilityId && t.CompanyId == companyId, ct);

        if (trip == null)
            return Result<TripProfitabilityAnalysisDto>.Failure("El viaje especificado no existe.");

        if (trip.ClosureStatus != TripOperationalClosureStatus.CerradoOperativamente && trip.ClosureStatus != TripOperationalClosureStatus.AuditadoFinanciero)
        {
            return Result<TripProfitabilityAnalysisDto>.Failure(
                "Solo los viajes con cierre operativo formalizado pueden someterse a auditoría financiera.");
        }

        var prevStatus = trip.ClosureStatus.ToString();
        if (request.Approved)
        {
            trip.ClosureStatus = TripOperationalClosureStatus.AuditadoFinanciero;
        }

        trip.ClosureNotes = string.IsNullOrWhiteSpace(trip.ClosureNotes) 
            ? $"[Auditoría: {request.AuditorNotes}]" 
            : $"{trip.ClosureNotes} | [Auditoría: {request.AuditorNotes}]";

        trip.UpdatedAtUtc = DateTime.UtcNow;
        trip.UpdatedBy = user;

        var auditLog = new TripHistoricalAuditLog
        {
            CompanyId = companyId,
            TripFolio = trip.TripFolio,
            EventType = "AuditoriaFinanciera",
            PreviousStatus = prevStatus,
            NewStatus = trip.ClosureStatus.ToString(),
            Description = $"Auditoría financiera realizada (Aprobado: {request.Approved}). Notas: {request.AuditorNotes}",
            TriggeredByUser = user,
            ActionHashSha256 = ComputeSha256($"{trip.TripFolio}|AUDIT|{request.Approved}|{user}|{DateTime.UtcNow:O}")
        };
        _dbContext.TripHistoricalAuditLogs.Add(auditLog);

        await _dbContext.SaveChangesAsync(ct);
        return Result<TripProfitabilityAnalysisDto>.Success(MapToDto(trip));
    }

    public async Task<Result<IReadOnlyList<TripHistoricalAuditLogDto>>> GetTripHistoricalLogsAsync(
        int companyId, string tripFolio, CancellationToken ct = default)
    {
        var query = _dbContext.TripHistoricalAuditLogs
            .AsNoTracking()
            .Where(l => l.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(tripFolio))
        {
            var normalized = tripFolio.Trim();
            query = query.Where(l => l.TripFolio == normalized);
        }

        var logs = await query
            .OrderByDescending(l => l.EventTimestampUtc)
            .Take(200)
            .Select(l => new TripHistoricalAuditLogDto(
                l.Id,
                l.CompanyId,
                l.TripFolio,
                l.EventType,
                l.PreviousStatus,
                l.NewStatus,
                l.Description,
                l.TriggeredByUser,
                l.EventTimestampUtc,
                l.ActionHashSha256,
                l.Comments))
            .ToListAsync(ct);

        return Result<IReadOnlyList<TripHistoricalAuditLogDto>>.Success(logs);
    }

    public async Task<Result<TripCostsSummaryDto>> GetTripCostsSummaryAsync(int companyId, CancellationToken ct = default)
    {
        var query = _dbContext.TripProfitabilities
            .AsNoTracking()
            .Where(t => t.CompanyId == companyId);

        var totalTrips = await query.CountAsync(ct);
        if (totalTrips == 0)
        {
            return Result<TripCostsSummaryDto>.Success(new TripCostsSummaryDto(0, 0, 0, 0m, 0m, 0m, 0m, 0m));
        }

        var pendingTariff = await query.CountAsync(t => t.ClosureStatus == TripOperationalClosureStatus.CompletadoPendienteTarifa, ct);
        var closedTrips = await query.CountAsync(t => t.ClosureStatus == TripOperationalClosureStatus.CerradoOperativamente || t.ClosureStatus == TripOperationalClosureStatus.AuditadoFinanciero, ct);
        var avgContributionMargin = await query.AverageAsync(t => t.ContributionMargin, ct);
        var avgNetMarginPct = await query.AverageAsync(t => t.NetProfitMarginPercentage, ct);
        var totalRev = await query.SumAsync(t => t.FreightRevenue, ct);
        var totalCost = await query.SumAsync(t => t.TotalOperatingCost, ct);
        var totalNetProfit = totalRev - totalCost;

        var summary = new TripCostsSummaryDto(
            totalTrips,
            pendingTariff,
            closedTrips,
            Math.Round(avgContributionMargin, 2),
            Math.Round(avgNetMarginPct, 2),
            Math.Round(totalRev, 2),
            Math.Round(totalCost, 2),
            Math.Round(totalNetProfit, 2));

        return Result<TripCostsSummaryDto>.Success(summary);
    }

    private static TripProfitabilityAnalysisDto MapToDto(TripProfitabilityAnalysis t)
    {
        return new TripProfitabilityAnalysisDto(
            t.Id,
            t.CompanyId,
            t.TripFolio,
            t.AssignmentOrderId,
            t.FreightOrderId,
            t.CustomerName,
            t.Origin,
            t.Destination,
            t.TractorUnitCode,
            t.DriverFullName,
            t.TotalDistanceKm,
            t.FreightRevenue,
            t.DieselFuelCost,
            t.TollCost,
            t.DriverPayrollCost,
            t.MaintenanceProjectedCost,
            t.AdministrativeExpensesCost,
            t.TotalOperatingCost,
            t.ContributionMargin,
            t.NetProfitMarginPercentage,
            t.CostPerKm,
            t.ClosureTypeId,
            t.ClosureType?.Name,
            t.ClosureStatus,
            t.ProfitabilityStatus,
            t.ClosingDigitalSignatureSha256,
            t.ClosureNotes,
            t.CreatedAtUtc);
    }

    private static string ComputeSha256(string input)
    {
        return Vortex.Common.Security.AuditDigestHelper.ComputeHexLower(input);
    }
}
