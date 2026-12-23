using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Security.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class SecurityEscortService
{
    public async Task<Result<IReadOnlyList<RemoteEngineCutProtocolDto>>> GetEngineCutProtocolsAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var records = await _dbContext.RemoteEngineCutProtocols
                .Where(p => p.CompanyId == companyId)
                .OrderByDescending(p => p.CreatedAtUtc)
                .ToListAsync(cancellationToken);

            var dtos = records.Select(MapToEngineCutDto).ToList();
            return Result<IReadOnlyList<RemoteEngineCutProtocolDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<RemoteEngineCutProtocolDto>>.Failure($"Error al consultar protocolos de paro de motor: {ex.Message}");
        }
    }

    public async Task<Result<RemoteEngineCutProtocolDto>> RequestEngineCutAsync(
        int companyId,
        RequestEngineCutRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ISecurityEscortAndRiskPolicy>(companyId);
            var safetyEval = policy.EvaluateEngineCutSafety(request.CurrentSpeedKmH, request.TriggerReason);

            if (!safetyEval.IsAllowed)
            {
                return Result<RemoteEngineCutProtocolDto>.Failure(safetyEval.Message, "UNSAFE_ENGINE_CUT");
            }

            var count = await _dbContext.RemoteEngineCutProtocols
                .CountAsync(p => p.CompanyId == companyId, cancellationToken);
            var folio = $"PARO-2026-{(count + 1):D5}";

            var protocol = new RemoteEngineCutProtocol(
                id: 0,
                companyId: companyId,
                folio: folio,
                unitId: request.UnitId,
                tractorEconomicNumber: request.TractorEconomicNumber,
                triggerReason: request.TriggerReason,
                requestedBy: request.RequestedBy,
                executionType: request.ExecutionType,
                currentSpeedKmH: request.CurrentSpeedKmH)
            {
                AuthorizedBy = request.AuthorizedBy ?? "SUPERVISOR_C2",
                LatitudeAtExecution = request.Latitude,
                LongitudeAtExecution = request.Longitude,
                LocationDescriptionAtExecution = request.LocationDescription,
                Status = "COMANDO_ENVIADO_AVL",
                ExecutedAtUtc = DateTime.UtcNow,
                Notes = safetyEval.Message
            };

            _dbContext.RemoteEngineCutProtocols.Add(protocol);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<RemoteEngineCutProtocolDto>.Success(MapToEngineCutDto(protocol));
        }
        catch (Exception ex)
        {
            return Result<RemoteEngineCutProtocolDto>.Failure($"Error al emitir comando de paro de motor: {ex.Message}");
        }
    }

    public async Task<Result<RemoteEngineCutProtocolDto>> RestoreEngineCutAsync(
        int companyId,
        int id,
        RestoreEngineCutRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var protocol = await _dbContext.RemoteEngineCutProtocols
                .FirstOrDefaultAsync(p => p.Id == id && p.CompanyId == companyId, cancellationToken);

            if (protocol == null)
            {
                return Result<RemoteEngineCutProtocolDto>.Failure($"Protocolo de paro con ID {id} no encontrado.", "NOT_FOUND");
            }

            protocol.Status = "MOTOR_RESTABLECIDO";
            protocol.RestoredAtUtc = DateTime.UtcNow;
            protocol.RestoredBy = request.RestoredBy;
            protocol.Notes = $"{protocol.Notes} | Restablecido: {request.Reason}".Trim(' ', '|');

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<RemoteEngineCutProtocolDto>.Success(MapToEngineCutDto(protocol));
        }
        catch (Exception ex)
        {
            return Result<RemoteEngineCutProtocolDto>.Failure($"Error al restablecer motor: {ex.Message}");
        }
    }

    public async Task<Result<SecurityRiskDashboardSummaryDto>> GetSecurityDashboardSummaryAsync(
        int companyId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var claims = await _dbContext.AccidentClaimRecords
                .Where(c => c.CompanyId == companyId)
                .OrderByDescending(c => c.IncidentDateUtc)
                .ToListAsync(cancellationToken);

            var escorts = await _dbContext.SecurityEscortMissions
                .Where(m => m.CompanyId == companyId)
                .OrderByDescending(m => m.ScheduledStartUtc)
                .ToListAsync(cancellationToken);

            var engineCuts = await _dbContext.RemoteEngineCutProtocols
                .Where(p => p.CompanyId == companyId)
                .OrderByDescending(p => p.CreatedAtUtc)
                .ToListAsync(cancellationToken);

            int activeClaimsCount = claims.Count(c => c.Status != "CONCLUIDO_FINIQUITO");
            decimal totalCost = claims.Sum(c => c.TotalIncidentCostMxn);
            int activeEscortsCount = escorts.Count(e => e.Status == "EN_RANGO_ACTIVA" || e.Status == "PROGRAMADA");
            int escortsCompletedMonth = escorts.Count(e => e.Status == "FINALIZADA_SEGURA");
            int activeEngineCutsCount = engineCuts.Count(p => p.Status == "COMANDO_ENVIADO_AVL" || p.Status == "CONFIRMADO_MOTOR_DETENIDO");

            var summary = new SecurityRiskDashboardSummaryDto(
                ActiveAccidentClaimsCount: activeClaimsCount,
                TotalSiniestrosYearToDate: claims.Count,
                TotalClaimsCostMxnYearToDate: totalCost,
                ActiveEscortMissionsCount: activeEscortsCount,
                TotalEscortsCompletedMonthToDate: escortsCompletedMonth,
                ActiveEngineCutBlocksCount: activeEngineCutsCount,
                RecentClaims: claims.Take(10).Select(MapToClaimDto).ToList(),
                ActiveEscorts: escorts.Where(e => e.Status != "FINALIZADA_SEGURA").Take(10).Select(MapToEscortDto).ToList(),
                RecentEngineCuts: engineCuts.Take(10).Select(MapToEngineCutDto).ToList());

            return Result<SecurityRiskDashboardSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            return Result<SecurityRiskDashboardSummaryDto>.Failure($"Error al generar tablero de seguridad: {ex.Message}");
        }
    }

    internal static AccidentClaimRecordDto MapToClaimDto(AccidentClaimRecord c) =>
        new(
            c.Id,
            c.CompanyId,
            c.Folio,
            c.InsuranceClaimNumber,
            c.InternalReportFolio,
            c.InsuranceCompany,
            c.AssignmentOrderId,
            c.OrderFolio,
            c.UnitId,
            c.TractorEconomicNumber,
            c.Trailer1EconomicNumber,
            c.Trailer2EconomicNumber,
            c.DollyEconomicNumber,
            c.OperatorId,
            c.OperatorName,
            c.IncidentDateUtc,
            c.LocationDescription,
            c.Latitude,
            c.Longitude,
            c.IncidentType,
            c.Severity,
            c.HasInjuries,
            c.HasFatalities,
            c.IsCompanyAtFault,
            c.TowingCostMxn,
            c.TrafficFinesCostMxn,
            c.MaintenanceRepairCostMxn,
            c.InsuranceDeductibleCostMxn,
            c.WithOperatorCharge,
            c.OperatorChargeAmountMxn,
            c.TotalIncidentCostMxn,
            c.Status,
            c.StatusTractorEquipment,
            c.StatusTrailerEquipment,
            c.AdjusterName,
            c.AdjusterPhone,
            c.Notes);

    internal static SecurityEscortMissionDto MapToEscortDto(SecurityEscortMission m) =>
        new(
            m.Id,
            m.CompanyId,
            m.Folio,
            m.AssignmentOrderId,
            m.OrderFolio,
            m.CustomerName,
            m.TractorEconomicNumber,
            m.TrailerEconomicNumber,
            m.OperatorName,
            m.EscortType,
            m.SecurityVendorName,
            m.EscortVehiclePlates,
            m.LeadOfficerName,
            m.LeadOfficerPhone,
            m.RouteOrigin,
            m.RouteDestination,
            m.HighRiskCorridorName,
            m.Status,
            m.ScheduledStartUtc,
            m.ActualStartUtc,
            m.CompletedAtUtc,
            m.CheckpointsReportedCount,
            m.Notes);

    internal static RemoteEngineCutProtocolDto MapToEngineCutDto(RemoteEngineCutProtocol p) =>
        new(
            p.Id,
            p.CompanyId,
            p.Folio,
            p.UnitId,
            p.TractorEconomicNumber,
            p.TriggerReason,
            p.RequestedBy,
            p.AuthorizedBy,
            p.ExecutionType,
            p.CurrentSpeedKmHAtExecution,
            p.LatitudeAtExecution,
            p.LongitudeAtExecution,
            p.LocationDescriptionAtExecution,
            p.Status,
            p.ExecutedAtUtc,
            p.RestoredAtUtc,
            p.RestoredBy,
            p.Notes);
}
