using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SpecializedOperationsPayrollService
{
    public async Task<IReadOnlyList<SpecializedBonusRuleDto>> GetProductivityBonusRulesAsync(int companyId, CancellationToken ct = default)
    {

        var rules = await _context.SpecializedProductivityBonusRules
            .Where(b => b.CompanyId == companyId)
            .OrderBy(b => b.BonusCode)
            .ToListAsync(ct);

        return rules.Select(b => new SpecializedBonusRuleDto(
            b.Id, b.CompanyId, b.BonusCode, b.BonusName, b.PositionCategory, b.CalculationMetric,
            b.TargetThreshold, b.BaseBonusAmount, b.OverachievementBonusAmount, b.IsTaxable, b.IsActive
        )).ToList();
    }

    public async Task<SpecializedBonusRuleDto> UpsertProductivityBonusRuleAsync(int companyId, UpsertProductivityBonusRequest request, CancellationToken ct = default)
    {
        var existing = await _context.SpecializedProductivityBonusRules
            .FirstOrDefaultAsync(b => b.CompanyId == companyId && b.BonusCode == request.BonusCode, ct);

        if (existing == null)
        {
            existing = new SpecializedProductivityBonusRule
            {
                CompanyId = companyId,
                BonusCode = request.BonusCode,
                CreatedBy = "BONUS_ADMIN"
            };
            _context.SpecializedProductivityBonusRules.Add(existing);
        }

        existing.BonusName = request.BonusName;
        existing.PositionCategory = request.PositionCategory;
        existing.CalculationMetric = request.CalculationMetric;
        existing.TargetThreshold = request.TargetThreshold;
        existing.BaseBonusAmount = request.BaseBonusAmount;
        existing.OverachievementBonusAmount = request.OverachievementBonusAmount;
        existing.IsTaxable = request.IsTaxable;
        existing.IsActive = request.IsActive;
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return new SpecializedBonusRuleDto(
            existing.Id, existing.CompanyId, existing.BonusCode, existing.BonusName, existing.PositionCategory,
            existing.CalculationMetric, existing.TargetThreshold, existing.BaseBonusAmount,
            existing.OverachievementBonusAmount, existing.IsTaxable, existing.IsActive
        );
    }

    public async Task<IReadOnlyList<CorporateBenefitPackageDto>> GetCorporateBenefitPackagesAsync(int companyId, CancellationToken ct = default)
    {

        var packages = await _context.CorporateBenefitPackageRules
            .Where(p => p.CompanyId == companyId)
            .OrderBy(p => p.PackageCode)
            .ToListAsync(ct);

        return packages.Select(p => new CorporateBenefitPackageDto(
            p.Id, p.CompanyId, p.PackageCode, p.PackageName, p.ApplicableCategory,
            p.GroceryVoucherMonthlyAmount, p.SavingsFundEmployerMatchPercentage,
            p.LifeInsuranceCoverageAmount, p.TransportationStipendDailyAmount,
            p.MajorMedicalInsuranceCoverage, p.IsActive
        )).ToList();
    }

    public async Task<CorporateBenefitPackageDto> UpsertCorporateBenefitPackageAsync(int companyId, UpsertBenefitPackageRequest request, CancellationToken ct = default)
    {
        var existing = await _context.CorporateBenefitPackageRules
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.PackageCode == request.PackageCode, ct);

        if (existing == null)
        {
            existing = new CorporateBenefitPackageRule
            {
                CompanyId = companyId,
                PackageCode = request.PackageCode,
                CreatedBy = "BENEFITS_DIRECTOR"
            };
            _context.CorporateBenefitPackageRules.Add(existing);
        }

        existing.PackageName = request.PackageName;
        existing.ApplicableCategory = request.ApplicableCategory;
        existing.GroceryVoucherMonthlyAmount = request.GroceryVoucherMonthlyAmount;
        existing.SavingsFundEmployerMatchPercentage = request.SavingsFundEmployerMatchPercentage;
        existing.LifeInsuranceCoverageAmount = request.LifeInsuranceCoverageAmount;
        existing.TransportationStipendDailyAmount = request.TransportationStipendDailyAmount;
        existing.MajorMedicalInsuranceCoverage = request.MajorMedicalInsuranceCoverage;
        existing.IsActive = request.IsActive;
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return new CorporateBenefitPackageDto(
            existing.Id, existing.CompanyId, existing.PackageCode, existing.PackageName, existing.ApplicableCategory,
            existing.GroceryVoucherMonthlyAmount, existing.SavingsFundEmployerMatchPercentage,
            existing.LifeInsuranceCoverageAmount, existing.TransportationStipendDailyAmount,
            existing.MajorMedicalInsuranceCoverage, existing.IsActive
        );
    }

    public async Task<IReadOnlyList<FleetGroupDeductionDto>> GetFleetGroupDeductionsAsync(int companyId, CancellationToken ct = default)
    {

        var deductions = await _context.FleetGroupDeductionRules
            .Where(d => d.CompanyId == companyId)
            .OrderBy(d => d.DeductionCode)
            .ToListAsync(ct);

        return deductions.Select(d => new FleetGroupDeductionDto(
            d.Id, d.CompanyId, d.DeductionCode, d.DeductionName, d.TargetGroup, d.DeductionType,
            d.AmountOrPercentage, d.Frequency, d.SatDeductionKey, d.AccountingAccountCode,
            d.RequiresSoxTokenToModify, d.IsActive
        )).ToList();
    }

    public async Task<FleetGroupDeductionDto> UpsertFleetGroupDeductionAsync(int companyId, UpsertFleetGroupDeductionRequest request, CancellationToken ct = default)
    {
        var policy = GetPolicy(companyId);
        if (request.RequiresSoxTokenToModify || policy.RequiresStrictSoxCompliance)
        {
            if (!policy.ValidateSecurityToken(request.SoxSecurityToken, request.DeductionCode))
            {
                throw new InvalidOperationException($"Gobernanza Control Interno: Token de seguridad HMAC-SHA256 obligatorio para actualizar la deducción grupal '{request.DeductionCode}'.");
            }
        }

        var existing = await _context.FleetGroupDeductionRules
            .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.DeductionCode == request.DeductionCode, ct);

        if (existing == null)
        {
            existing = new FleetGroupDeductionRule
            {
                CompanyId = companyId,
                DeductionCode = request.DeductionCode,
                CreatedBy = "PAYROLL_ADMIN"
            };
            _context.FleetGroupDeductionRules.Add(existing);
        }

        existing.DeductionName = request.DeductionName;
        existing.TargetGroup = request.TargetGroup;
        existing.DeductionType = request.DeductionType;
        existing.AmountOrPercentage = request.AmountOrPercentage;
        existing.Frequency = request.Frequency;
        existing.SatDeductionKey = request.SatDeductionKey;
        existing.AccountingAccountCode = request.AccountingAccountCode;
        existing.RequiresSoxTokenToModify = request.RequiresSoxTokenToModify;
        existing.IsActive = request.IsActive;
        existing.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return new FleetGroupDeductionDto(
            existing.Id, existing.CompanyId, existing.DeductionCode, existing.DeductionName, existing.TargetGroup,
            existing.DeductionType, existing.AmountOrPercentage, existing.Frequency, existing.SatDeductionKey,
            existing.AccountingAccountCode, existing.RequiresSoxTokenToModify, existing.IsActive
        );
    }

    public async Task<IReadOnlyList<UnionDeathBenefitSupportDto>> GetUnionSupportsAsync(int companyId, CancellationToken ct = default)
    {
        var list = await _context.UnionDeathBenefitSupportRecords
            .AsNoTracking()
            .Where(s => !s.IsDeleted && (companyId == 0 || s.CompanyId == companyId))
            .OrderByDescending(s => s.Id)
            .ToListAsync(ct);

        return list.Select(s => new UnionDeathBenefitSupportDto(
            s.Id, s.CompanyId, s.OperatorId, s.OperatorName, s.SupportType, s.BeneficiaryName,
            s.TotalAmount, s.AmountPerOperator, s.ActiveContributingOperatorsCount,
            s.InstallmentDays, s.EffectiveDate, s.IsDeductionSuspended, s.SuspendedBy,
            s.SuspendedAtUtc, s.Status
        )).ToList();
    }

    public async Task<UnionDeathBenefitSupportDto> CreateUnionSupportAsync(int companyId, CreateUnionSupportRequest request, CancellationToken ct = default)
    {
        var record = new UnionDeathBenefitSupportRecord
        {
            CompanyId = companyId,
            OperatorId = request.OperatorId,
            OperatorName = request.OperatorName,
            SupportType = string.IsNullOrWhiteSpace(request.SupportType) ? "DEFUNCION" : request.SupportType.ToUpperInvariant(),
            BeneficiaryName = request.BeneficiaryName,
            TotalAmount = request.TotalAmount,
            AmountPerOperator = request.AmountPerOperator,
            ActiveContributingOperatorsCount = request.ActiveContributingOperatorsCount,
            InstallmentDays = request.InstallmentDays,
            EffectiveDate = request.EffectiveDate ?? DateTime.UtcNow,
            IsDeductionSuspended = false,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = _tenantContext?.CurrentUser ?? "PAYROLL_ADMIN"
        };

        _context.UnionDeathBenefitSupportRecords.Add(record);
        await _context.SaveChangesAsync(ct);

        return new UnionDeathBenefitSupportDto(
            record.Id, record.CompanyId, record.OperatorId, record.OperatorName, record.SupportType,
            record.BeneficiaryName, record.TotalAmount, record.AmountPerOperator,
            record.ActiveContributingOperatorsCount, record.InstallmentDays, record.EffectiveDate,
            record.IsDeductionSuspended, record.SuspendedBy, record.SuspendedAtUtc, record.Status
        );
    }

    public async Task<bool> ToggleSuspendUnionSupportAsync(int companyId, int supportId, bool suspend, CancellationToken ct = default)
    {
        var record = await _context.UnionDeathBenefitSupportRecords
            .FirstOrDefaultAsync(s => s.Id == supportId && !s.IsDeleted && (companyId == 0 || s.CompanyId == companyId), ct);

        if (record == null)
            return false;

        record.IsDeductionSuspended = suspend;
        record.SuspendedBy = suspend ? (_tenantContext?.CurrentUser ?? "PAYROLL_ADMIN") : null;
        record.SuspendedAtUtc = suspend ? DateTime.UtcNow : null;
        record.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return true;
    }
}
