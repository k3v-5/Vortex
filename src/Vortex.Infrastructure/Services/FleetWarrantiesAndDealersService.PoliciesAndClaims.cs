using Vortex.Application.Features.FleetWarrantiesAndDealers.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Vortex.Infrastructure.Services;

public partial class FleetWarrantiesAndDealersService
{
    public async Task<Result<IReadOnlyList<FleetOemWarrantyPolicyDto>>> GetPoliciesAsync(int companyId, string? filter = null, CancellationToken cancellationToken = default)
    {
        await EnsureSeededDataAsync(companyId, cancellationToken);

        var query = _dbContext.FleetOemWarrantyPolicies
            .Where(p => p.CompanyId == companyId)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim().ToLower();
            query = query.Where(p =>
                p.PolicyFolio.ToLower().Contains(f) ||
                p.OemManufacturer.ToLower().Contains(f) ||
                p.CoverageName.ToLower().Contains(f) ||
                p.EquipmentType.ToLower().Contains(f));
        }

        var list = await query
            .OrderByDescending(p => p.Id)
            .Select(p => new FleetOemWarrantyPolicyDto(
                p.Id,
                p.CompanyId,
                p.PolicyFolio,
                p.OemManufacturer,
                p.EquipmentType,
                p.CoverageName,
                p.StartDateUtc,
                p.ExpirationDateUtc,
                p.MaxKilometers,
                p.MaxEngineHours,
                p.LaborCoveragePercent,
                p.PartsCoveragePercent,
                p.DeductibleUsd,
                p.DeductibleMxn,
                p.Status,
                p.Remarks
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<FleetOemWarrantyPolicyDto>>.Success(list);
    }

    public async Task<Result<FleetOemWarrantyPolicyDto>> CreatePolicyAsync(CreateWarrantyPolicyRequest request, CancellationToken cancellationToken = default)
    {
        var policy = new FleetOemWarrantyPolicy
        {
            CompanyId = request.CompanyId,
            PolicyFolio = request.PolicyFolio.Trim().ToUpper(),
            OemManufacturer = request.OemManufacturer.Trim().ToUpper(),
            EquipmentType = request.EquipmentType.Trim().ToUpper(),
            CoverageName = request.CoverageName.Trim(),
            StartDateUtc = request.StartDateUtc,
            ExpirationDateUtc = request.ExpirationDateUtc,
            MaxKilometers = request.MaxKilometers,
            MaxEngineHours = request.MaxEngineHours,
            LaborCoveragePercent = request.LaborCoveragePercent,
            PartsCoveragePercent = request.PartsCoveragePercent,
            DeductibleUsd = request.DeductibleUsd,
            DeductibleMxn = request.DeductibleMxn,
            Status = "ACTIVE",
            Remarks = request.Remarks,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "OPERATOR"
        };

        _dbContext.FleetOemWarrantyPolicies.Add(policy);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new FleetOemWarrantyPolicyDto(
            policy.Id,
            policy.CompanyId,
            policy.PolicyFolio,
            policy.OemManufacturer,
            policy.EquipmentType,
            policy.CoverageName,
            policy.StartDateUtc,
            policy.ExpirationDateUtc,
            policy.MaxKilometers,
            policy.MaxEngineHours,
            policy.LaborCoveragePercent,
            policy.PartsCoveragePercent,
            policy.DeductibleUsd,
            policy.DeductibleMxn,
            policy.Status,
            policy.Remarks
        );

        return Result<FleetOemWarrantyPolicyDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<FleetWarrantyClaimDto>>> GetClaimsAsync(int companyId, string? filter = null, CancellationToken cancellationToken = default)
    {
        await EnsureSeededDataAsync(companyId, cancellationToken);

        var query = _dbContext.FleetWarrantyClaims
            .Where(c => c.CompanyId == companyId)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var f = filter.Trim().ToLower();
            query = query.Where(c =>
                c.ClaimFolio.ToLower().Contains(f) ||
                c.VehicleVin.ToLower().Contains(f) ||
                c.UnitNumber.ToLower().Contains(f) ||
                c.Status.ToLower().Contains(f));
        }

        var list = await query
            .OrderByDescending(c => c.Id)
            .Select(c => new FleetWarrantyClaimDto(
                c.Id,
                c.CompanyId,
                c.ClaimFolio,
                c.PolicyId,
                c.VehicleVin,
                c.UnitNumber,
                c.OdometerKm,
                c.EngineHours,
                c.DealerAgencyId,
                c.ServiceOrderId,
                c.FailureDateUtc,
                c.ClaimSubmissionDateUtc,
                c.TechnicalDiagnosis,
                c.ClaimedPartsAmountMxn,
                c.ClaimedLaborAmountMxn,
                c.TotalClaimedMxn,
                c.ApprovedAmountMxn,
                c.Status,
                c.ApprovalRejectionNotes,
                c.CoreReturnTrackingNumber
            ))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<FleetWarrantyClaimDto>>.Success(list);
    }

    public async Task<Result<FleetWarrantyClaimDto>> CreateClaimAsync(CreateWarrantyClaimRequest request, CancellationToken cancellationToken = default)
    {
        var policy = await _dbContext.FleetOemWarrantyPolicies
            .FirstOrDefaultAsync(p => p.Id == request.PolicyId && p.CompanyId == request.CompanyId, cancellationToken);

        if (policy == null)
            return Result<FleetWarrantyClaimDto>.Failure("La póliza de garantía especificada no existe.", "POLICY_NOT_FOUND");

        var policyConfig = _tenantPolicyProvider.GetPolicy<IFleetWarrantiesAndDealersPolicy>(request.CompanyId);
        var maxDays = policyConfig.GetMaxDaysToSubmitWarrantyClaim(request.CompanyId);
        var daysSinceFailure = (DateTime.UtcNow - request.FailureDateUtc).TotalDays;

        if (daysSinceFailure > maxDays)
        {
            _logger.LogWarning("Reclamo de garantía {ClaimFolio} fuera de tiempo ({Days} días vs máx {MaxDays})",
                request.ClaimFolio, (int)daysSinceFailure, maxDays);
        }

        var totalClaimed = request.ClaimedPartsAmountMxn + request.ClaimedLaborAmountMxn;

        var claim = new FleetWarrantyClaim
        {
            CompanyId = request.CompanyId,
            ClaimFolio = request.ClaimFolio.Trim().ToUpper(),
            PolicyId = request.PolicyId,
            VehicleVin = request.VehicleVin.Trim().ToUpper(),
            UnitNumber = request.UnitNumber.Trim().ToUpper(),
            OdometerKm = request.OdometerKm,
            EngineHours = request.EngineHours,
            DealerAgencyId = request.DealerAgencyId,
            ServiceOrderId = request.ServiceOrderId,
            FailureDateUtc = request.FailureDateUtc,
            ClaimSubmissionDateUtc = DateTime.UtcNow,
            TechnicalDiagnosis = request.TechnicalDiagnosis.Trim(),
            ClaimedPartsAmountMxn = request.ClaimedPartsAmountMxn,
            ClaimedLaborAmountMxn = request.ClaimedLaborAmountMxn,
            TotalClaimedMxn = totalClaimed,
            ApprovedAmountMxn = 0m,
            Status = "SUBMITTED_TO_OEM",
            CoreReturnTrackingNumber = request.CoreReturnTrackingNumber,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "WORKSHOP_SUPERVISOR"
        };

        _dbContext.FleetWarrantyClaims.Add(claim);

        var vinAssignment = await _dbContext.VehicleVinWarrantyAssignments
            .FirstOrDefaultAsync(v => v.VehicleVin == claim.VehicleVin && v.CompanyId == request.CompanyId, cancellationToken);
        if (vinAssignment != null)
        {
            vinAssignment.ActiveClaimsCount++;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new FleetWarrantyClaimDto(
            claim.Id,
            claim.CompanyId,
            claim.ClaimFolio,
            claim.PolicyId,
            claim.VehicleVin,
            claim.UnitNumber,
            claim.OdometerKm,
            claim.EngineHours,
            claim.DealerAgencyId,
            claim.ServiceOrderId,
            claim.FailureDateUtc,
            claim.ClaimSubmissionDateUtc,
            claim.TechnicalDiagnosis,
            claim.ClaimedPartsAmountMxn,
            claim.ClaimedLaborAmountMxn,
            claim.TotalClaimedMxn,
            claim.ApprovedAmountMxn,
            claim.Status,
            claim.ApprovalRejectionNotes,
            claim.CoreReturnTrackingNumber
        );

        return Result<FleetWarrantyClaimDto>.Success(dto);
    }

    public async Task<Result<FleetWarrantyClaimDto>> SettleClaimAsync(SettleWarrantyClaimRequest request, CancellationToken cancellationToken = default)
    {
        var claim = await _dbContext.FleetWarrantyClaims
            .FirstOrDefaultAsync(c => c.Id == request.Id && c.CompanyId == request.CompanyId, cancellationToken);

        if (claim == null)
            return Result<FleetWarrantyClaimDto>.Failure("El reclamo de garantía no existe.", "CLAIM_NOT_FOUND");

        claim.ApprovedAmountMxn = request.ApprovedAmountMxn;
        claim.Status = request.Status;
        claim.ApprovalRejectionNotes = request.ApprovalRejectionNotes;
        claim.UpdatedAtUtc = DateTime.UtcNow;
        claim.UpdatedBy = "WARRANTY_ADMIN";

        if (request.Status == "APPROVED_CREDITED" && request.ApprovedAmountMxn > 0)
        {
            var vinAssignment = await _dbContext.VehicleVinWarrantyAssignments
                .FirstOrDefaultAsync(v => v.VehicleVin == claim.VehicleVin && v.CompanyId == request.CompanyId, cancellationToken);
            if (vinAssignment != null)
            {
                vinAssignment.TotalRecoveredAmountMxn += request.ApprovedAmountMxn;
                vinAssignment.ActiveClaimsCount = Math.Max(0, vinAssignment.ActiveClaimsCount - 1);
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        var dto = new FleetWarrantyClaimDto(
            claim.Id,
            claim.CompanyId,
            claim.ClaimFolio,
            claim.PolicyId,
            claim.VehicleVin,
            claim.UnitNumber,
            claim.OdometerKm,
            claim.EngineHours,
            claim.DealerAgencyId,
            claim.ServiceOrderId,
            claim.FailureDateUtc,
            claim.ClaimSubmissionDateUtc,
            claim.TechnicalDiagnosis,
            claim.ClaimedPartsAmountMxn,
            claim.ClaimedLaborAmountMxn,
            claim.TotalClaimedMxn,
            claim.ApprovedAmountMxn,
            claim.Status,
            claim.ApprovalRejectionNotes,
            claim.CoreReturnTrackingNumber
        );

        return Result<FleetWarrantyClaimDto>.Success(dto);
    }
}
