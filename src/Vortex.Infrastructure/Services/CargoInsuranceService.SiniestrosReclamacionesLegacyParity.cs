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

public partial class CargoInsuranceService
{
    public async Task<Result<IReadOnlyList<CargoInsuranceReclamationLegacyDto>>> ListReclamationsLegacyAsync(
        int companyId,
        string? status = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<IReadOnlyList<CargoInsuranceReclamationLegacyDto>>.Failure("Empresa requerida.");

        var query = from sub in _context.CargoInsuranceClaimLegacySubmissions.IgnoreQueryFilters().AsNoTracking()
                    join claim in _context.CargoDamageClaimRecords.IgnoreQueryFilters().AsNoTracking()
                        on sub.CargoDamageClaimRecordId equals claim.Id
                    where sub.CompanyId == companyId && !sub.IsDeleted && !claim.IsDeleted
                    select new { sub, claim };

        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalized = status.Trim().ToUpperInvariant();
            query = query.Where(x => x.sub.ClaimStatus.ToUpper() == normalized);
        }

        var rows = await query.OrderByDescending(x => x.sub.Id).ToListAsync(ct);
        var dtos = rows.Select(x => MapReclamationDto(x.sub, x.claim)).ToList();
        return Result<IReadOnlyList<CargoInsuranceReclamationLegacyDto>>.Success(dtos);
    }

    public async Task<Result<CargoInsuranceReclamationLegacyDto>> GetReclamationLegacyByIdAsync(
        int companyId,
        int id,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<CargoInsuranceReclamationLegacyDto>.Failure("Empresa requerida.");

        var row = await (from sub in _context.CargoInsuranceClaimLegacySubmissions.IgnoreQueryFilters().AsNoTracking()
                         join claim in _context.CargoDamageClaimRecords.IgnoreQueryFilters().AsNoTracking()
                             on sub.CargoDamageClaimRecordId equals claim.Id
                         where sub.CompanyId == companyId && sub.Id == id && !sub.IsDeleted && !claim.IsDeleted
                         select new { sub, claim })
            .FirstOrDefaultAsync(ct);

        if (row == null)
            return Result<CargoInsuranceReclamationLegacyDto>.Failure("Reclamación de seguro de carga no encontrada.", "NOT_FOUND");

        return Result<CargoInsuranceReclamationLegacyDto>.Success(MapReclamationDto(row.sub, row.claim));
    }

    public async Task<Result<CargoInsuranceReclamationLegacyDto>> SaveReclamationLegacyAsync(
        SaveCargoInsuranceReclamationLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0)
            return Result<CargoInsuranceReclamationLegacyDto>.Failure("Empresa requerida.");

        if (request.AssignmentOrderId <= 0)
            return Result<CargoInsuranceReclamationLegacyDto>.Failure("La orden de asignación es requerida.");

        if (string.IsNullOrWhiteSpace(request.CustomerBusinessName) || string.IsNullOrWhiteSpace(request.GoodsDescription))
            return Result<CargoInsuranceReclamationLegacyDto>.Failure("El cliente y la descripción de mercancía son requeridos.");

        if (request.ClaimedDamageAmount <= 0m)
            return Result<CargoInsuranceReclamationLegacyDto>.Failure("El monto reclamado debe ser mayor a cero.");

        VehicleCargoInsurancePolicy? linkedPolicy = null;
        if (request.VehicleCargoInsurancePolicyId is > 0)
        {
            linkedPolicy = await _context.VehicleCargoInsurancePolicies
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.CompanyId == request.CompanyId && p.Id == request.VehicleCargoInsurancePolicyId.Value && !p.IsDeleted, ct);

            if (linkedPolicy == null)
                return Result<CargoInsuranceReclamationLegacyDto>.Failure("La póliza de seguro indicada no pertenece a la empresa.", "NOT_FOUND");
        }

        if (request.AccidentSiniestroRecordId is > 0)
        {
            var siniestroExists = await _context.AccidentSiniestroRecords
                .IgnoreQueryFilters()
                .AnyAsync(s => s.CompanyId == request.CompanyId && s.Id == request.AccidentSiniestroRecordId.Value && !s.IsDeleted, ct);

            if (!siniestroExists)
                return Result<CargoInsuranceReclamationLegacyDto>.Failure("El siniestro vial indicado no pertenece a la empresa.", "NOT_FOUND");
        }

        var domainPolicy = _policyProvider.GetPolicy<ICargoInsurancePolicy>(request.CompanyId);
        var deductiblePercent = linkedPolicy?.DeductiveCargoPercent ?? domainPolicy.DefaultDeductibleCargoPercent;
        var deductibleAmount = Math.Round(request.ClaimedDamageAmount * (deductiblePercent / 100m), 2);
        var (insuranceCovered, operatorLiability, companyAbsorbed) = domainPolicy.CalculateClaimLiabilityDistribution(
            request.ClaimedDamageAmount,
            deductiblePercent,
            request.IsOperatorNegligent,
            request.OperatorMonthlySalary);

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var claimStatus = string.IsNullOrWhiteSpace(request.ClaimStatus) ? "ABIERTO" : request.ClaimStatus.Trim().ToUpperInvariant();
        var resolutionType = string.IsNullOrWhiteSpace(request.ResolutionType) ? "EN_REVISION" : request.ResolutionType.Trim().ToUpperInvariant();
        var now = DateTime.UtcNow;

        CargoInsuranceClaimLegacySubmission? submission = null;
        CargoDamageClaimRecord? claimRecord = null;

        if (request.Id > 0)
        {
            submission = await _context.CargoInsuranceClaimLegacySubmissions
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(s => s.CompanyId == request.CompanyId && s.Id == request.Id && !s.IsDeleted, ct);

            if (submission == null)
                return Result<CargoInsuranceReclamationLegacyDto>.Failure("Reclamación no encontrada para actualizar.", "NOT_FOUND");

            claimRecord = await _context.CargoDamageClaimRecords
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.Id == submission.CargoDamageClaimRecordId && !c.IsDeleted, ct);

            if (claimRecord == null)
                return Result<CargoInsuranceReclamationLegacyDto>.Failure("Registro maestro de reclamación no encontrado.", "NOT_FOUND");

            UpdateClaimRecord(claimRecord, request, deductibleAmount, insuranceCovered, operatorLiability, companyAbsorbed, claimStatus, resolutionType, actor, now);
            submission.VehicleCargoInsurancePolicyId = linkedPolicy?.Id;
            submission.AccidentSiniestroRecordId = request.AccidentSiniestroRecordId;
            submission.ClaimNumber = string.IsNullOrWhiteSpace(request.ClaimNumber) ? submission.ClaimNumber : request.ClaimNumber.Trim().ToUpperInvariant();
            submission.DamageOrigin = request.DamageOrigin.Trim().ToUpperInvariant();
            submission.IsOperatorNegligent = request.IsOperatorNegligent;
            submission.PolicyAppliedCode = domainPolicy.GetType().Name;
            submission.ClaimStatus = claimStatus;
            submission.ResolutionNotes = request.ResolutionNotes?.Trim() ?? string.Empty;
            submission.UpdatedBy = actor;
            submission.UpdatedAtUtc = now;
        }
        else
        {
            if (request.CargoDamageClaimRecordId is > 0)
            {
                claimRecord = await _context.CargoDamageClaimRecords
                    .IgnoreQueryFilters()
                    .FirstOrDefaultAsync(c => c.CompanyId == request.CompanyId && c.Id == request.CargoDamageClaimRecordId.Value && !c.IsDeleted, ct);

                if (claimRecord == null)
                    return Result<CargoInsuranceReclamationLegacyDto>.Failure("Registro maestro de reclamación no encontrado.", "NOT_FOUND");

                UpdateClaimRecord(claimRecord, request, deductibleAmount, insuranceCovered, operatorLiability, companyAbsorbed, claimStatus, resolutionType, actor, now);
            }
            else
            {
                var count = await _context.CargoDamageClaimRecords.IgnoreQueryFilters().CountAsync(c => c.CompanyId == request.CompanyId, ct);
                claimRecord = new CargoDamageClaimRecord
                {
                    CompanyId = request.CompanyId,
                    ClaimFolio = $"CLM-{now:yyyyMM}-{(count + 1):D4}",
                    CreatedBy = actor,
                    CreatedAtUtc = now
                };
                UpdateClaimRecord(claimRecord, request, deductibleAmount, insuranceCovered, operatorLiability, companyAbsorbed, claimStatus, resolutionType, actor, now);
                await _context.CargoDamageClaimRecords.AddAsync(claimRecord, ct);
                await _context.SaveChangesAsync(ct);
            }

            submission = new CargoInsuranceClaimLegacySubmission
            {
                CompanyId = request.CompanyId,
                CargoDamageClaimRecordId = claimRecord.Id,
                VehicleCargoInsurancePolicyId = linkedPolicy?.Id,
                AccidentSiniestroRecordId = request.AccidentSiniestroRecordId,
                ClaimFolio = claimRecord.ClaimFolio,
                ClaimNumber = string.IsNullOrWhiteSpace(request.ClaimNumber) ? claimRecord.ClaimFolio : request.ClaimNumber.Trim().ToUpperInvariant(),
                DamageOrigin = request.DamageOrigin.Trim().ToUpperInvariant(),
                IsOperatorNegligent = request.IsOperatorNegligent,
                PolicyAppliedCode = domainPolicy.GetType().Name,
                ClaimStatus = claimStatus,
                ResolutionNotes = request.ResolutionNotes?.Trim() ?? string.Empty,
                CreatedBy = actor,
                CreatedAtUtc = now
            };
            await _context.CargoInsuranceClaimLegacySubmissions.AddAsync(submission, ct);
        }

        await _context.SaveChangesAsync(ct);
        return Result<CargoInsuranceReclamationLegacyDto>.Success(MapReclamationDto(submission, claimRecord));
    }

    public async Task<Result<string>> DeleteReclamationLegacyAsync(
        int companyId,
        int id,
        string user,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<string>.Failure("Empresa requerida.");

        var submission = await _context.CargoInsuranceClaimLegacySubmissions
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.CompanyId == companyId && s.Id == id && !s.IsDeleted, ct);

        if (submission == null)
            return Result<string>.Failure("Reclamación no encontrada.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var now = DateTime.UtcNow;
        submission.ClaimStatus = "CANCELADA";
        submission.IsDeleted = true;
        submission.DeletedBy = actor;
        submission.DeletedAtUtc = now;

        await _context.SaveChangesAsync(ct);
        return Result<string>.Success("Reclamación cancelada correctamente.");
    }

    private static void UpdateClaimRecord(
        CargoDamageClaimRecord claim,
        SaveCargoInsuranceReclamationLegacyRequest request,
        decimal deductibleAmount,
        decimal insuranceCovered,
        decimal operatorLiability,
        decimal companyAbsorbed,
        string claimStatus,
        string resolutionType,
        string actor,
        DateTime now)
    {
        claim.AccidentSiniestroRecordId = request.AccidentSiniestroRecordId;
        claim.AssignmentOrderId = request.AssignmentOrderId;
        claim.AssignmentOrderFolio = request.AssignmentOrderFolio.Trim();
        claim.CustomerId = request.CustomerId;
        claim.CustomerBusinessName = request.CustomerBusinessName.Trim();
        claim.GoodsDescription = request.GoodsDescription.Trim();
        claim.SerialOrVinNumber = request.SerialOrVinNumber?.Trim();
        claim.DamageOrigin = request.DamageOrigin.Trim().ToUpperInvariant();
        claim.DamageExternalPart = request.DamageExternalPart.Trim();
        claim.DamageType = request.DamageType.Trim();
        claim.DamageSeverity = request.DamageSeverity.Trim();
        claim.ClaimedDamageAmount = request.ClaimedDamageAmount;
        claim.AssessedDamageAmount = request.ClaimedDamageAmount;
        claim.DeductibleApplicableAmount = deductibleAmount;
        claim.InsuranceCoveredAmount = insuranceCovered;
        claim.OperatorLiabilityAmount = operatorLiability;
        claim.CompanyAbsorbedAmount = companyAbsorbed;
        claim.ClaimStatus = claimStatus;
        claim.ResolutionType = resolutionType;
        claim.ResolutionNotes = request.ResolutionNotes?.Trim() ?? string.Empty;
        claim.UpdatedBy = actor;
        claim.UpdatedAtUtc = now;
    }

    private static CargoInsuranceReclamationLegacyDto MapReclamationDto(
        CargoInsuranceClaimLegacySubmission sub,
        CargoDamageClaimRecord claim)
    {
        var pct = claim.ClaimedDamageAmount > 0m
            ? Math.Round((claim.DeductibleApplicableAmount / claim.ClaimedDamageAmount) * 100m, 2)
            : 0m;

        return new CargoInsuranceReclamationLegacyDto(
            sub.Id,
            sub.CompanyId,
            claim.Id,
            sub.VehicleCargoInsurancePolicyId,
            sub.AccidentSiniestroRecordId,
            claim.ClaimFolio,
            sub.ClaimNumber,
            claim.AssignmentOrderId,
            claim.AssignmentOrderFolio,
            claim.CustomerBusinessName,
            claim.GoodsDescription,
            sub.DamageOrigin,
            claim.ClaimedDamageAmount,
            pct,
            claim.DeductibleApplicableAmount,
            claim.InsuranceCoveredAmount,
            claim.OperatorLiabilityAmount,
            claim.CompanyAbsorbedAmount,
            sub.PolicyAppliedCode,
            sub.ClaimStatus,
            claim.ResolutionType,
            sub.ResolutionNotes,
            sub.CreatedAtUtc);
    }
}
