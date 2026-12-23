using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class FuelDieselAuditService
{
    public async Task<Result<List<FuelDispensationSummaryDto>>> GetFuelDispensationsAsync(int companyId, string? status = null, CancellationToken ct = default)
    {
        var query = _dbContext.FuelDispensations
            .AsNoTracking()
            .Where(d => d.CompanyId == companyId && !d.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(d => d.Status == status);
        }

        var entities = await query.OrderByDescending(d => d.DispensedAtUtc).ToListAsync(ct);

        var voucherIds = entities.Select(e => e.FuelVoucherId).Distinct().ToList();
        var vouchers = await _dbContext.FuelVouchers
            .AsNoTracking()
            .Where(v => voucherIds.Contains(v.Id))
            .ToDictionaryAsync(v => v.Id, v => v.VoucherFolio, ct);

        var dtos = entities.Select(e => MapDispensationToDto(e, vouchers.GetValueOrDefault(e.FuelVoucherId, string.Empty))).ToList();

        return Result<List<FuelDispensationSummaryDto>>.Success(dtos);
    }

    public async Task<Result<FuelDispensationSummaryDto>> CreateFuelDispensationAsync(RegisterFuelDispensationRequest request, CancellationToken ct = default)
    {
        var val = await _dispensationValidator.ValidateAsync(request, ct);
        if (!val.IsValid)
        {
            return Result<FuelDispensationSummaryDto>.Failure(string.Join(" ", val.Errors.Select(e => e.ErrorMessage)));
        }

        var voucher = await _dbContext.FuelVouchers
            .FirstOrDefaultAsync(v => v.Id == request.FuelVoucherId && v.CompanyId == request.CompanyId && !v.IsDeleted, ct);

        if (voucher == null)
        {
            return Result<FuelDispensationSummaryDto>.Failure("El vale de combustible no existe.");
        }

        if (voucher.Status == "DESPACHADO" || voucher.Status == "CONCILIADO")
        {
            return Result<FuelDispensationSummaryDto>.Failure($"El vale {voucher.VoucherFolio} ya fue surtido o conciliado previamente.");
        }

        if (voucher.Status == "CANCELADO" || voucher.Status == "VENCIDO")
        {
            return Result<FuelDispensationSummaryDto>.Failure($"No se puede surtir un vale en estatus {voucher.Status}.");
        }

        var policy = _tenantPolicyProvider.GetPolicy<IFuelDieselAuditPolicy>(request.CompanyId);

        var geofenceResult = policy.ValidateStationGeofence(voucher.StationLatitude, voucher.StationLongitude, request.DispensationLatitude, request.DispensationLongitude);
        if (!geofenceResult.IsSuccess)
        {
            return Result<FuelDispensationSummaryDto>.Failure(geofenceResult.Error);
        }

        var distance = Math.Max(0, request.CurrentOdometerKm - voucher.PreviousOdometerKm);
        var calculatedKml = (request.DispensedLiters > 0 && distance > 0)
            ? Math.Round((decimal)distance / request.DispensedLiters, 2)
            : voucher.ExpectedKmPerLiter;

        var digitalSeal = policy.GenerateDispensationDigitalSeal(
            voucher.VoucherFolio,
            voucher.TractorPlate,
            voucher.DriverLicenseNumber,
            request.DispensedLiters,
            request.CurrentOdometerKm,
            calculatedKml,
            request.DispensedAtUtc,
            request.CompanyId);

        var totalAmount = Math.Round(request.DispensedLiters * request.PricePerLiter, 2);

        var dispensation = new FuelDispensation
        {
            CompanyId = request.CompanyId,
            FuelVoucherId = voucher.Id,
            DispensationTicketFolio = request.DispensationTicketFolio,
            DispensedLiters = request.DispensedLiters,
            PricePerLiter = request.PricePerLiter,
            TotalAmountMxn = totalAmount,
            DispensedAtUtc = request.DispensedAtUtc,
            PumpDispenserNumber = request.PumpDispenserNumber,
            CurrentOdometerKm = request.CurrentOdometerKm,
            OdometerDistanceTraveledKm = distance,
            CalculatedKmPerLiter = calculatedKml,
            DispensationLatitude = request.DispensationLatitude,
            DispensationLongitude = request.DispensationLongitude,
            IsInsideAuthorizedGeofence = geofenceResult.IsSuccess,
            OdometerPhotoUrl = request.OdometerPhotoUrl,
            PumpTicketPhotoUrl = request.PumpTicketPhotoUrl,
            DigitalSealSha256 = digitalSeal,
            Status = "SURTIDO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.RegisteredByUsername
        };

        voucher.Status = "DESPACHADO";
        voucher.UpdatedAtUtc = DateTime.UtcNow;
        voucher.UpdatedBy = request.RegisteredByUsername;

        var auditLog = new FuelVoucherAuditLog
        {
            CompanyId = request.CompanyId,
            FuelVoucherId = voucher.Id,
            VoucherFolio = voucher.VoucherFolio,
            EventType = "SURTIDO",
            PreviousStateJson = "{\"Status\":\"EMITIDO\"}",
            NewStateJson = $"{{\"Status\":\"DESPACHADO\",\"Ticket\":\"{request.DispensationTicketFolio}\",\"Liters\":{request.DispensedLiters}}}",
            ReasonOrNotes = $"Despacho de combustible registrado con ticket {request.DispensationTicketFolio}",
            PerformedByUsername = request.RegisteredByUsername,
            PerformedAtUtc = DateTime.UtcNow,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.RegisteredByUsername
        };

        _dbContext.FuelDispensations.Add(dispensation);
        _dbContext.FuelVoucherAuditLogs.Add(auditLog);
        await _dbContext.SaveChangesAsync(ct);

        return Result<FuelDispensationSummaryDto>.Success(MapDispensationToDto(dispensation, voucher.VoucherFolio));
    }

    public async Task<Result<List<FuelEcmPerformanceAuditDto>>> GetEcmAuditsAsync(int companyId, bool? onlyAnomalies = null, CancellationToken ct = default)
    {
        var query = _dbContext.FuelEcmPerformanceAudits
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && !a.IsDeleted);

        if (onlyAnomalies == true)
        {
            query = query.Where(a => a.AnomalyDetected);
        }

        var entities = await query.OrderByDescending(a => a.CreatedAtUtc).ToListAsync(ct);
        var dtos = entities.Select(MapEcmAuditToDto).ToList();

        return Result<List<FuelEcmPerformanceAuditDto>>.Success(dtos);
    }

    public async Task<Result<FuelEcmPerformanceAuditDto>> AuditEcmPerformanceAsync(AuditEcmPerformanceRequest request, CancellationToken ct = default)
    {
        var val = await _ecmAuditValidator.ValidateAsync(request, ct);
        if (!val.IsValid)
        {
            return Result<FuelEcmPerformanceAuditDto>.Failure(string.Join(" ", val.Errors.Select(e => e.ErrorMessage)));
        }

        var policy = _tenantPolicyProvider.GetPolicy<IFuelDieselAuditPolicy>(request.CompanyId);
        var assessment = policy.AuditEcmPerformance(request.TargetKmPerLiter, request.EcmMeasuredKmPerLiter, request.TotalDistanceKm, request.DispensedLiters);

        var pumpKml = (request.DispensedLiters > 0 && request.TotalDistanceKm > 0)
            ? Math.Round(request.TotalDistanceKm / request.DispensedLiters, 2)
            : request.EcmMeasuredKmPerLiter;

        var audit = new FuelEcmPerformanceAudit
        {
            CompanyId = request.CompanyId,
            UnitTractorId = request.UnitTractorId,
            TractorEconomicNumber = $"T-{request.UnitTractorId}",
            DriverEmployeeId = request.DriverEmployeeId,
            DriverFullName = request.DriverEmployeeId.HasValue ? $"Operador #{request.DriverEmployeeId}" : "Sin Asignar",
            AssignmentOrderId = request.AssignmentOrderId,
            AssignmentOrderFolio = request.AssignmentOrderId.HasValue ? $"OA-{request.AssignmentOrderId}" : null,
            RouteTargetKmPerLiter = request.TargetKmPerLiter,
            EcmMeasuredKmPerLiter = request.EcmMeasuredKmPerLiter,
            PumpDispensedKmPerLiter = pumpKml,
            VariancePercentage = assessment.VariancePercentage,
            FuelTheftSuspectedLiters = assessment.EstimatedTheftLiters,
            AnomalyDetected = assessment.AnomalyDetected,
            AnomalyClassification = assessment.Classification,
            InvestigationNotes = assessment.AssessmentSummary,
            IsInvestigated = !assessment.AnomalyDetected,
            InvestigatedByUsername = !assessment.AnomalyDetected ? request.PerformedByUsername : null,
            InvestigatedAtUtc = !assessment.AnomalyDetected ? DateTime.UtcNow : null,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.PerformedByUsername
        };

        _dbContext.FuelEcmPerformanceAudits.Add(audit);
        await _dbContext.SaveChangesAsync(ct);

        return Result<FuelEcmPerformanceAuditDto>.Success(MapEcmAuditToDto(audit));
    }

    public async Task<Result<FuelEcmPerformanceAuditDto>> InvestigateFuelAnomalyAsync(InvestigateFuelAnomalyRequest request, CancellationToken ct = default)
    {
        var val = await _anomalyValidator.ValidateAsync(request, ct);
        if (!val.IsValid)
        {
            return Result<FuelEcmPerformanceAuditDto>.Failure(string.Join(" ", val.Errors.Select(e => e.ErrorMessage)));
        }

        var audit = await _dbContext.FuelEcmPerformanceAudits
            .FirstOrDefaultAsync(a => a.Id == request.AuditRecordId && !a.IsDeleted, ct);

        if (audit == null)
        {
            return Result<FuelEcmPerformanceAuditDto>.Failure("El registro de auditoría telemática no existe.");
        }

        audit.IsInvestigated = true;
        audit.InvestigatedByUsername = request.InvestigatedByUsername;
        audit.InvestigatedAtUtc = DateTime.UtcNow;
        audit.AnomalyClassification = request.NewClassification;
        audit.InvestigationNotes = $"{audit.InvestigationNotes} | Dictamen de investigación: {request.InvestigationNotes} por {request.InvestigatedByUsername}";
        audit.UpdatedAtUtc = DateTime.UtcNow;
        audit.UpdatedBy = request.InvestigatedByUsername;

        await _dbContext.SaveChangesAsync(ct);

        return Result<FuelEcmPerformanceAuditDto>.Success(MapEcmAuditToDto(audit));
    }
}
