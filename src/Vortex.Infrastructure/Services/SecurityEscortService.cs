using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.Security.DTOs;
using Vortex.Application.Features.Security.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Vortex.Infrastructure.Services;

public partial class SecurityEscortService : ISecurityEscortService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;

    public SecurityEscortService(VortexDbContext dbContext, ITenantPolicyProvider policyProvider)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
    }

    public async Task<Result<IReadOnlyList<SecurityEscortMissionDto>>> GetSecurityEscortsAsync(
        int companyId,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.SecurityEscortMissions
                .Where(m => m.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(m => m.Status == status);
            }

            var records = await query
                .OrderByDescending(m => m.ScheduledStartUtc)
                .ToListAsync(cancellationToken);

            var dtos = records.Select(MapToEscortDto).ToList();
            return Result<IReadOnlyList<SecurityEscortMissionDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<SecurityEscortMissionDto>>.Failure($"Error al consultar misiones de custodia: {ex.Message}");
        }
    }

    public async Task<Result<SecurityEscortMissionDto>> CreateSecurityEscortAsync(
        int companyId,
        CreateSecurityEscortRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ISecurityEscortAndRiskPolicy>(companyId);
            var reqEval = policy.EvaluateEscortRequirement(request.CargoValueMxn, request.IsNightTravel, request.HighRiskCorridorName);

            var count = await _dbContext.SecurityEscortMissions
                .CountAsync(m => m.CompanyId == companyId, cancellationToken);
            var folio = $"CUST-2026-{(count + 1):D5}";

            string escortTypeToUse = !string.IsNullOrWhiteSpace(request.EscortType) && request.EscortType != "AUTO"
                ? request.EscortType
                : (reqEval.RequiresEscort ? reqEval.RecommendedEscortType : "CUSTODIA_SATELITAL_DEDICADA");

            var mission = new SecurityEscortMission(
                id: 0,
                companyId: companyId,
                folio: folio,
                orderFolio: request.OrderFolio ?? string.Empty,
                customerName: request.CustomerName ?? string.Empty,
                tractorEconomicNumber: request.TractorEconomicNumber,
                escortType: escortTypeToUse,
                highRiskCorridorName: request.HighRiskCorridorName ?? string.Empty,
                scheduledStartUtc: request.ScheduledStartUtc)
            {
                AssignmentOrderId = request.AssignmentOrderId,
                TrailerEconomicNumber = request.TrailerEconomicNumber ?? string.Empty,
                OperatorName = request.OperatorName ?? string.Empty,
                SecurityVendorName = request.SecurityVendorName ?? "C2 Central de Monitoreo",
                EscortVehiclePlates = request.EscortVehiclePlates ?? string.Empty,
                LeadOfficerName = request.LeadOfficerName ?? string.Empty,
                LeadOfficerPhone = request.LeadOfficerPhone ?? string.Empty,
                RouteOrigin = request.RouteOrigin ?? string.Empty,
                RouteDestination = request.RouteDestination ?? string.Empty,
                Status = "PROGRAMADA",
                Notes = reqEval.Reason
            };

            _dbContext.SecurityEscortMissions.Add(mission);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<SecurityEscortMissionDto>.Success(MapToEscortDto(mission));
        }
        catch (Exception ex)
        {
            return Result<SecurityEscortMissionDto>.Failure($"Error al programar misión de custodia: {ex.Message}");
        }
    }

    public async Task<Result<SecurityEscortMissionDto>> UpdateSecurityEscortStatusAsync(
        int companyId,
        int id,
        UpdateSecurityEscortStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var mission = await _dbContext.SecurityEscortMissions
                .FirstOrDefaultAsync(m => m.Id == id && m.CompanyId == companyId, cancellationToken);

            if (mission == null)
            {
                return Result<SecurityEscortMissionDto>.Failure($"Misión de custodia con ID {id} no encontrada.", "NOT_FOUND");
            }

            mission.Status = request.Status;
            mission.CheckpointsReportedCount += request.CheckpointsIncrement;

            if (request.Status == "EN_RANGO_ACTIVA" && mission.ActualStartUtc == null)
            {
                mission.ActualStartUtc = DateTime.UtcNow;
            }
            else if (request.Status == "FINALIZADA_SEGURA")
            {
                mission.CompletedAtUtc = DateTime.UtcNow;
            }

            if (!string.IsNullOrWhiteSpace(request.Notes))
            {
                mission.Notes = $"{mission.Notes} | {request.Notes}".Trim(' ', '|');
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<SecurityEscortMissionDto>.Success(MapToEscortDto(mission));
        }
        catch (Exception ex)
        {
            return Result<SecurityEscortMissionDto>.Failure($"Error al actualizar custodia: {ex.Message}");
        }
    }
}
