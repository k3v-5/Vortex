using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.PhysicalInspection;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class PhysicalInspectionService
{
    public async Task<Result<InspectionDamageEvidenceDto>> CreateDamageEvidenceAsync(
        int companyId, int inspectionId, CreateInspectionDamageEvidenceCommand command, CancellationToken ct = default)
    {
        var validation = await _evidenceValidator.ValidateAsync(command, ct);
        if (!validation.IsValid)
        {
            return Result<InspectionDamageEvidenceDto>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var inspection = await _dbContext.Nom068PhysicalMechanicalInspections
                .FirstOrDefaultAsync(i => i.Id == inspectionId && !i.IsDeleted && (companyId == 0 || i.CompanyId == companyId), ct);

            if (inspection == null)
            {
                return Result<InspectionDamageEvidenceDto>.Failure($"Inspección con ID {inspectionId} no existe.");
            }

            var evidence = new InspectionDamageEvidence
            {
                CompanyId = companyId,
                PhysicalMechanicalInspectionId = inspectionId,
                ComponentReference = command.ComponentReference.Trim(),
                PositionNumber = command.PositionNumber,
                DamageType = command.DamageType?.Trim() ?? "Evidencia Visual",
                PhotoEvidenceUrl = command.PhotoEvidenceUrl.Trim(),
                Observations = command.Observations?.Trim() ?? string.Empty,
                IsCriticalEvidence = command.IsCriticalEvidence
            };

            _dbContext.InspectionDamageEvidences.Add(evidence);
            await _dbContext.SaveChangesAsync(ct);

            return Result<InspectionDamageEvidenceDto>.Success(MapEvidenceToDto(evidence));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al agregar evidencia fotográfica a la inspección {InspectionId}", inspectionId);
            return Result<InspectionDamageEvidenceDto>.Failure("No fue posible guardar la evidencia de daño.");
        }
    }

    public async Task<Result<List<InspectionDamageEvidenceDto>>> GetDamageEvidencesByInspectionAsync(
        int inspectionId, int companyId, CancellationToken ct = default)
    {
        try
        {
            var evidences = await _dbContext.InspectionDamageEvidences
                .Where(e => e.PhysicalMechanicalInspectionId == inspectionId && !e.IsDeleted && (companyId == 0 || e.CompanyId == companyId))
                .OrderBy(e => e.PositionNumber)
                .ToListAsync(ct);

            return Result<List<InspectionDamageEvidenceDto>>.Success(evidences.Select(MapEvidenceToDto).ToList());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar evidencias de la inspección {InspectionId}", inspectionId);
            return Result<List<InspectionDamageEvidenceDto>>.Failure("Error al consultar evidencias.");
        }
    }

    public async Task<Result<VerifyTirePressureResult>> VerifyTirePressureAsync(
        int companyId, VerifyTirePressureCommand command, CancellationToken ct = default)
    {
        var validation = await _tireValidator.ValidateAsync(command, ct);
        if (!validation.IsValid)
        {
            return Result<VerifyTirePressureResult>.Failure(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            var policy = _policyProvider.GetPolicy<IPhysicalInspectionPolicy>(companyId);
            bool isCompliant = policy.IsTirePressureCompliant(command.MeasuredPsi, command.StandardPsi);
            double diff = Math.Round(Math.Abs(command.MeasuredPsi - command.StandardPsi), 2);

            string status = isCompliant
                ? $"CONFORME: Presión {command.MeasuredPsi} PSI dentro de la tolerancia permitida (±{policy.TirePressureTolerancePsi} PSI respecto a {command.StandardPsi} PSI)."
                : $"NO CONFORME: Desviación de {diff} PSI excede la tolerancia máxima permitida de ±{policy.TirePressureTolerancePsi} PSI. Requiere calibración o revisión de ponchadura.";

            var result = new VerifyTirePressureResult(
                IsCompliant: isCompliant,
                MeasuredPsi: command.MeasuredPsi,
                StandardPsi: command.StandardPsi,
                DifferencePsi: diff,
                MaxAllowedTolerancePsi: policy.TirePressureTolerancePsi,
                StatusDescription: status
            );

            return await Task.FromResult(Result<VerifyTirePressureResult>.Success(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al verificar presión de llanta para unidad {Unit}", command.UnitEconomicNumber);
            return Result<VerifyTirePressureResult>.Failure("Error al verificar la calibración de presión.");
        }
    }

    public async Task<Result<PhysicalInspectionDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default)
    {
        try
        {
            var inspections = await _dbContext.Nom068PhysicalMechanicalInspections
                .Where(i => !i.IsDeleted && (companyId == 0 || i.CompanyId == companyId))
                .ToListAsync(ct);

            var preTrips = await _dbContext.PreTripInspectionRecords
                .Where(p => !p.IsDeleted && (companyId == 0 || p.CompanyId == companyId))
                .ToListAsync(ct);

            int totalInspections = inspections.Count;
            int passed = inspections.Count(i => i.OverallResult == InspectionOverallResult.Passed);
            int passedObs = inspections.Count(i => i.OverallResult == InspectionOverallResult.PassedWithObservations);
            int outOfService = inspections.Count(i => i.OverallResult == InspectionOverallResult.OutOfServiceRejected || !i.CanCirculate);

            int activePreTrips = preTrips.Count(p => p.InspectionDateTimeUtc.Date == DateTime.UtcNow.Date);
            if (activePreTrips == 0 && preTrips.Count > 0) activePreTrips = preTrips.Count;

            int approvedPreTrips = preTrips.Count(p => p.IsApprovedForDispatch);
            int blockedPreTrips = preTrips.Count(p => !p.IsApprovedForDispatch);
            int criticalDefects = inspections.Sum(i => i.CriticalDefectsCount);

            decimal sctRate = totalInspections > 0
                ? Math.Round(((decimal)(passed + passedObs) / totalInspections) * 100m, 2)
                : 100m;

            var summary = new PhysicalInspectionDashboardSummaryDto(
                TotalInspectionsCount: totalInspections,
                PassedCount: passed,
                PassedWithObservationsCount: passedObs,
                OutOfServiceCount: outOfService,
                ActivePreTripsToday: activePreTrips,
                ApprovedPreTripsCount: approvedPreTrips,
                BlockedPreTripsCount: blockedPreTrips,
                CriticalDefectsDetected: criticalDefects,
                SctCompliancePercentage: sctRate
            );

            return Result<PhysicalInspectionDashboardSummaryDto>.Success(summary);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al calcular KPIs del dashboard de inspecciones físico-mecánicas");
            return Result<PhysicalInspectionDashboardSummaryDto>.Failure("Error al generar resumen ejecutivo de inspecciones.");
        }
    }
}
