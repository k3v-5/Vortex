using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class CargoInsuranceService
{
    public async Task<PagedResult<CargoDamageClaimRecordDto>> GetCargoClaimsAsync(int companyId, int page = 1, int pageSize = 20, string? status = null, CancellationToken ct = default)
    {
        var query = _context.CargoDamageClaimRecords
            .AsNoTracking()
            .Where(c => c.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(c => c.ClaimStatus == status);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CargoDamageClaimRecordDto(
                c.Id,
                c.CompanyId,
                c.ClaimFolio,
                c.AccidentSiniestroRecordId,
                c.AssignmentOrderId,
                c.AssignmentOrderFolio,
                c.CustomerId,
                c.CustomerBusinessName,
                c.GoodsDescription,
                c.SerialOrVinNumber,
                c.DamageOrigin,
                c.DamageExternalPart,
                c.DamageType,
                c.DamageSeverity,
                c.ClaimedDamageAmount,
                c.AssessedDamageAmount,
                c.DeductibleApplicableAmount,
                c.InsuranceCoveredAmount,
                c.OperatorLiabilityAmount,
                c.CompanyAbsorbedAmount,
                c.ResolutionType,
                c.ClaimStatus,
                c.IsQualityInspectionApproved,
                c.QualityInspectorUser,
                c.QualityInspectedAtUtc,
                c.ResolutionNotes,
                c.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return new PagedResult<CargoDamageClaimRecordDto>(items, total, page, pageSize);
    }

    public async Task<Result<CargoDamageClaimRecordDto>> CreateCargoDamageClaimAsync(CreateCargoDamageClaimRecordDto dto, int companyId, string user, CancellationToken ct = default)
    {
        var validator = new CreateCargoDamageClaimRecordValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<CargoDamageClaimRecordDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var policy = _policyProvider.GetPolicy<ICargoInsurancePolicy>(companyId);
        var deductiblePercent = policy.DefaultDeductibleCargoPercent;

        var (insuranceCovered, operatorLiability, companyAbsorbed) = policy.CalculateClaimLiabilityDistribution(
            dto.ClaimedDamageAmount,
            deductiblePercent,
            dto.IsOperatorNegligent,
            dto.OperatorMonthlySalary);

        var now = DateTime.UtcNow;
        var countThisMonth = await _context.CargoDamageClaimRecords
            .CountAsync(c => c.CompanyId == companyId && c.CreatedAtUtc.Year == now.Year && c.CreatedAtUtc.Month == now.Month, ct);
        var claimFolio = $"CLM-{now:yyyyMM}-{(countThisMonth + 1):D4}";

        var claim = new CargoDamageClaimRecord
        {
            CompanyId = companyId,
            ClaimFolio = claimFolio,
            AccidentSiniestroRecordId = dto.AccidentSiniestroRecordId,
            AssignmentOrderId = dto.AssignmentOrderId,
            AssignmentOrderFolio = dto.AssignmentOrderFolio.Trim(),
            CustomerId = dto.CustomerId,
            CustomerBusinessName = dto.CustomerBusinessName.Trim(),
            GoodsDescription = dto.GoodsDescription.Trim(),
            SerialOrVinNumber = dto.SerialOrVinNumber?.Trim(),
            DamageOrigin = dto.DamageOrigin.Trim(),
            DamageExternalPart = dto.DamageExternalPart?.Trim() ?? string.Empty,
            DamageType = dto.DamageType?.Trim() ?? string.Empty,
            DamageSeverity = dto.DamageSeverity?.Trim() ?? string.Empty,
            ClaimedDamageAmount = dto.ClaimedDamageAmount,
            AssessedDamageAmount = dto.ClaimedDamageAmount,
            DeductibleApplicableAmount = Math.Round(dto.ClaimedDamageAmount * (deductiblePercent / 100m), 2),
            InsuranceCoveredAmount = insuranceCovered,
            OperatorLiabilityAmount = operatorLiability,
            CompanyAbsorbedAmount = companyAbsorbed,
            ResolutionType = "EN_REVISION",
            ClaimStatus = "ABIERTO",
            IsQualityInspectionApproved = true,
            QualityInspectorUser = user,
            QualityInspectedAtUtc = now,
            ResolutionNotes = dto.ResolutionNotes?.Trim() ?? string.Empty,
            CreatedAtUtc = now,
            CreatedBy = user
        };

        _context.CargoDamageClaimRecords.Add(claim);
        await _context.SaveChangesAsync(ct);

        var resultDto = new CargoDamageClaimRecordDto(
            claim.Id, claim.CompanyId, claim.ClaimFolio, claim.AccidentSiniestroRecordId,
            claim.AssignmentOrderId, claim.AssignmentOrderFolio, claim.CustomerId, claim.CustomerBusinessName,
            claim.GoodsDescription, claim.SerialOrVinNumber, claim.DamageOrigin, claim.DamageExternalPart,
            claim.DamageType, claim.DamageSeverity, claim.ClaimedDamageAmount, claim.AssessedDamageAmount,
            claim.DeductibleApplicableAmount, claim.InsuranceCoveredAmount, claim.OperatorLiabilityAmount,
            claim.CompanyAbsorbedAmount, claim.ResolutionType, claim.ClaimStatus,
            claim.IsQualityInspectionApproved, claim.QualityInspectorUser, claim.QualityInspectedAtUtc,
            claim.ResolutionNotes, claim.CreatedAtUtc
        );

        return Result<CargoDamageClaimRecordDto>.Success(resultDto);
    }

    public async Task<Result<CargoDamageClaimRecordDto>> ResolveCargoDamageClaimAsync(int claimId, string resolutionType, string notes, int companyId, string user, CancellationToken ct = default)
    {
        var claim = await _context.CargoDamageClaimRecords
            .FirstOrDefaultAsync(c => c.Id == claimId && c.CompanyId == companyId, ct);

        if (claim == null)
            return Result<CargoDamageClaimRecordDto>.Failure($"No se encontró el reclamo con ID {claimId}.");

        claim.ResolutionType = resolutionType.Trim();
        claim.ResolutionNotes = notes.Trim();
        claim.ClaimStatus = resolutionType == "IMPROCEDENTE" ? "RECHAZADO" : "FINIQUITADO";
        claim.UpdatedAtUtc = DateTime.UtcNow;
        claim.UpdatedBy = user;

        await _context.SaveChangesAsync(ct);

        var resultDto = new CargoDamageClaimRecordDto(
            claim.Id, claim.CompanyId, claim.ClaimFolio, claim.AccidentSiniestroRecordId,
            claim.AssignmentOrderId, claim.AssignmentOrderFolio, claim.CustomerId, claim.CustomerBusinessName,
            claim.GoodsDescription, claim.SerialOrVinNumber, claim.DamageOrigin, claim.DamageExternalPart,
            claim.DamageType, claim.DamageSeverity, claim.ClaimedDamageAmount, claim.AssessedDamageAmount,
            claim.DeductibleApplicableAmount, claim.InsuranceCoveredAmount, claim.OperatorLiabilityAmount,
            claim.CompanyAbsorbedAmount, claim.ResolutionType, claim.ClaimStatus,
            claim.IsQualityInspectionApproved, claim.QualityInspectorUser, claim.QualityInspectedAtUtc,
            claim.ResolutionNotes, claim.CreatedAtUtc
        );

        return Result<CargoDamageClaimRecordDto>.Success(resultDto);
    }

    public async Task<PagedResult<InsuranceIndemnificationRecoveryDto>> GetIndemnificationsAsync(int companyId, int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var query = _context.InsuranceIndemnificationRecoveries
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(r => r.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new InsuranceIndemnificationRecoveryDto(
                r.Id, r.CompanyId, r.RecoveryFolio, r.AccidentSiniestroRecordId, r.CargoDamageClaimRecordId,
                r.InsuranceCarrierName, r.PaymentConcept, r.IndemnifiedGrossAmount, r.DeductibleSubtractedAmount,
                r.NetSettlementPaidAmount, r.Currency, r.SettlementDateUtc, r.PaymentMethod,
                r.BankReferenceTrackingNumber, r.BankAccountId, r.RecoveryStatus, r.Notes, r.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return new PagedResult<InsuranceIndemnificationRecoveryDto>(items, total, page, pageSize);
    }

    public async Task<Result<InsuranceIndemnificationRecoveryDto>> CreateIndemnificationRecoveryAsync(RegisterIndemnificationRecoveryDto dto, int companyId, string user, CancellationToken ct = default)
    {
        var validator = new RegisterIndemnificationRecoveryValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<InsuranceIndemnificationRecoveryDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var siniestro = await _context.AccidentSiniestroRecords
            .FirstOrDefaultAsync(s => s.Id == dto.AccidentSiniestroRecordId && s.CompanyId == companyId, ct);

        if (siniestro == null)
            return Result<InsuranceIndemnificationRecoveryDto>.Failure($"No se encontró el siniestro vial con ID {dto.AccidentSiniestroRecordId}.");

        var now = DateTime.UtcNow;
        var countThisMonth = await _context.InsuranceIndemnificationRecoveries
            .CountAsync(r => r.CompanyId == companyId && r.CreatedAtUtc.Year == now.Year && r.CreatedAtUtc.Month == now.Month, ct);
        var recoveryFolio = $"REC-{now:yyyyMM}-{(countThisMonth + 1):D4}";

        var netSettlement = Math.Max(0m, dto.IndemnifiedGrossAmount - dto.DeductibleSubtractedAmount);

        var recovery = new InsuranceIndemnificationRecovery
        {
            CompanyId = companyId,
            RecoveryFolio = recoveryFolio,
            AccidentSiniestroRecordId = dto.AccidentSiniestroRecordId,
            CargoDamageClaimRecordId = dto.CargoDamageClaimRecordId,
            InsuranceCarrierName = dto.InsuranceCarrierName.Trim(),
            PaymentConcept = dto.PaymentConcept.Trim(),
            IndemnifiedGrossAmount = dto.IndemnifiedGrossAmount,
            DeductibleSubtractedAmount = dto.DeductibleSubtractedAmount,
            NetSettlementPaidAmount = netSettlement,
            Currency = string.IsNullOrWhiteSpace(dto.Currency) ? "MXN" : dto.Currency.ToUpper(),
            SettlementDateUtc = now,
            PaymentMethod = string.IsNullOrWhiteSpace(dto.PaymentMethod) ? "TRANSFERENCIA_SPEI" : dto.PaymentMethod.Trim(),
            BankReferenceTrackingNumber = dto.BankReferenceTrackingNumber.Trim(),
            BankAccountId = dto.BankAccountId,
            RecoveryStatus = "RECUPERADO",
            Notes = dto.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = now,
            CreatedBy = user
        };

        _context.InsuranceIndemnificationRecoveries.Add(recovery);

        siniestro.SiniestroStatus = "INDEMNIZADO";
        siniestro.UpdatedAtUtc = now;
        siniestro.UpdatedBy = user;

        if (dto.CargoDamageClaimRecordId.HasValue)
        {
            var claim = await _context.CargoDamageClaimRecords
                .FirstOrDefaultAsync(c => c.Id == dto.CargoDamageClaimRecordId.Value && c.CompanyId == companyId, ct);
            if (claim != null)
            {
                claim.ResolutionType = "INDEMNIZADO_ASEGURADORA";
                claim.ClaimStatus = "FINIQUITADO";
                claim.UpdatedAtUtc = now;
                claim.UpdatedBy = user;
            }
        }

        await _context.SaveChangesAsync(ct);

        var recoveryDto = new InsuranceIndemnificationRecoveryDto(
            recovery.Id, recovery.CompanyId, recovery.RecoveryFolio, recovery.AccidentSiniestroRecordId,
            recovery.CargoDamageClaimRecordId, recovery.InsuranceCarrierName, recovery.PaymentConcept,
            recovery.IndemnifiedGrossAmount, recovery.DeductibleSubtractedAmount, recovery.NetSettlementPaidAmount,
            recovery.Currency, recovery.SettlementDateUtc, recovery.PaymentMethod,
            recovery.BankReferenceTrackingNumber, recovery.BankAccountId, recovery.RecoveryStatus,
            recovery.Notes, recovery.CreatedAtUtc
        );

        return Result<InsuranceIndemnificationRecoveryDto>.Success(recoveryDto);
    }
}
