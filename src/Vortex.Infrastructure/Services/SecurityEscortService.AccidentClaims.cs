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
    public async Task<Result<IReadOnlyList<AccidentClaimRecordDto>>> GetAccidentClaimsAsync(
        int companyId,
        string? status = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var query = _dbContext.AccidentClaimRecords
                .Where(c => c.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(c => c.Status == status);
            }

            var records = await query
                .OrderByDescending(c => c.IncidentDateUtc)
                .ToListAsync(cancellationToken);

            var dtos = records.Select(MapToClaimDto).ToList();
            return Result<IReadOnlyList<AccidentClaimRecordDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<AccidentClaimRecordDto>>.Failure($"Error al consultar siniestros: {ex.Message}");
        }
    }

    public async Task<Result<AccidentClaimRecordDto>> GetAccidentClaimByIdAsync(
        int companyId,
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var record = await _dbContext.AccidentClaimRecords
                .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId, cancellationToken);

            if (record == null)
            {
                return Result<AccidentClaimRecordDto>.Failure($"Siniestro con ID {id} no encontrado.", "NOT_FOUND");
            }

            return Result<AccidentClaimRecordDto>.Success(MapToClaimDto(record));
        }
        catch (Exception ex)
        {
            return Result<AccidentClaimRecordDto>.Failure($"Error al consultar detalle del siniestro: {ex.Message}");
        }
    }

    public async Task<Result<AccidentClaimRecordDto>> CreateAccidentClaimAsync(
        int companyId,
        CreateAccidentClaimRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<ISecurityEscortAndRiskPolicy>(companyId);

            var count = await _dbContext.AccidentClaimRecords
                .CountAsync(c => c.CompanyId == companyId, cancellationToken);
            var folio = $"SIN-2026-{(count + 1):D5}";

            var record = new AccidentClaimRecord(
                id: 0,
                companyId: companyId,
                folio: folio,
                insuranceClaimNumber: request.InsuranceClaimNumber,
                insuranceCompany: request.InsuranceCompany,
                tractorEconomicNumber: request.TractorEconomicNumber,
                operatorName: request.OperatorName,
                incidentType: request.IncidentType,
                severity: request.Severity,
                incidentDateUtc: request.IncidentDateUtc,
                locationDescription: request.LocationDescription)
            {
                InternalReportFolio = $"REP-INT-{(count + 1):D5}",
                AssignmentOrderId = request.AssignmentOrderId,
                OrderFolio = request.OrderFolio ?? string.Empty,
                UnitId = request.UnitId,
                Trailer1EconomicNumber = request.Trailer1EconomicNumber ?? string.Empty,
                OperatorId = request.OperatorId,
                Latitude = request.Latitude,
                Longitude = request.Longitude,
                HasInjuries = request.HasInjuries,
                HasFatalities = request.HasFatalities,
                IsCompanyAtFault = request.IsCompanyAtFault,
                TowingCostMxn = request.TowingCostMxn,
                TrafficFinesCostMxn = request.TrafficFinesCostMxn,
                MaintenanceRepairCostMxn = request.MaintenanceRepairCostMxn,
                InsuranceDeductibleCostMxn = request.InsuranceDeductibleCostMxn,
                AdjusterName = request.AdjusterName ?? string.Empty,
                AdjusterPhone = request.AdjusterPhone ?? string.Empty,
                Notes = request.Notes ?? string.Empty,
                Status = "REPORTADO",
                StatusTractorEquipment = (request.Severity == "FATAL" || request.Severity == "GRAVE") ? "EN_CORRALON" : "OPERATIVO",
                StatusTrailerEquipment = (request.Severity == "FATAL" || request.Severity == "GRAVE") ? "EN_CORRALON" : "OPERATIVO"
            };

            var liability = policy.CalculateOperatorLiability(record);
            record.WithOperatorCharge = liability.ShouldChargeOperator;
            record.OperatorChargeAmountMxn = liability.ChargeAmountMxn;

            _dbContext.AccidentClaimRecords.Add(record);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return Result<AccidentClaimRecordDto>.Success(MapToClaimDto(record));
        }
        catch (Exception ex)
        {
            return Result<AccidentClaimRecordDto>.Failure($"Error al registrar siniestro: {ex.Message}");
        }
    }

    public async Task<Result<AccidentClaimRecordDto>> UpdateAccidentClaimStatusAsync(
        int companyId,
        int id,
        UpdateAccidentClaimStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var record = await _dbContext.AccidentClaimRecords
                .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId, cancellationToken);

            if (record == null)
            {
                return Result<AccidentClaimRecordDto>.Failure($"Siniestro con ID {id} no encontrado.", "NOT_FOUND");
            }

            record.Status = request.Status;
            record.StatusTractorEquipment = request.StatusTractorEquipment;
            record.StatusTrailerEquipment = request.StatusTrailerEquipment;
            if (!string.IsNullOrWhiteSpace(request.Notes))
            {
                record.Notes = $"{record.Notes} | {request.Notes}".Trim(' ', '|');
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<AccidentClaimRecordDto>.Success(MapToClaimDto(record));
        }
        catch (Exception ex)
        {
            return Result<AccidentClaimRecordDto>.Failure($"Error al actualizar estatus de siniestro: {ex.Message}");
        }
    }
}
