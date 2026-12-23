using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class PayrollFiscalService
    {
        public async Task<List<TaxWithholdingBracketDto>> GetTaxBracketsAsync(int companyId, int fiscalYear, string? bracketType, string? periodicity, CancellationToken ct = default)
        {

            var query = _dbContext.TaxWithholdingBracketRecords
                .Where(b => b.CompanyId == companyId && b.FiscalYear == fiscalYear && b.IsActive);

            if (!string.IsNullOrWhiteSpace(bracketType))
                query = query.Where(b => b.BracketType == bracketType);

            if (!string.IsNullOrWhiteSpace(periodicity))
                query = query.Where(b => b.Periodicity == periodicity);

            var records = await query.OrderBy(b => b.Periodicity).ThenBy(b => b.LowerLimit).ToListAsync(ct);

            return records.Select(b => new TaxWithholdingBracketDto(
                b.Id,
                b.CompanyId,
                b.FiscalYear,
                b.BracketType,
                b.Periodicity,
                b.LowerLimit,
                b.UpperLimit,
                b.FixedFee,
                b.OverLimitPercentage,
                b.EmploymentSubsidyAmount,
                b.IsActive,
                b.Notes
            )).ToList();
        }

        public async Task<TaxWithholdingBracketDto> UpsertTaxBracketAsync(int companyId, UpsertTaxBracketRequest request, string? user, CancellationToken ct = default)
        {
            var existing = await _dbContext.TaxWithholdingBracketRecords
                .FirstOrDefaultAsync(b => b.CompanyId == companyId &&
                                          b.FiscalYear == request.FiscalYear &&
                                          b.BracketType == request.BracketType &&
                                          b.Periodicity == request.Periodicity &&
                                          b.LowerLimit == request.LowerLimit, ct);

            if (existing != null)
            {
                existing.UpperLimit = request.UpperLimit;
                existing.FixedFee = request.FixedFee;
                existing.OverLimitPercentage = request.OverLimitPercentage;
                existing.EmploymentSubsidyAmount = request.EmploymentSubsidyAmount;
                existing.Notes = request.Notes ?? string.Empty;
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = user ?? "SYSTEM";
            }
            else
            {
                existing = new TaxWithholdingBracketRecord
                {
                    CompanyId = companyId,
                    FiscalYear = request.FiscalYear,
                    BracketType = request.BracketType,
                    Periodicity = request.Periodicity,
                    LowerLimit = request.LowerLimit,
                    UpperLimit = request.UpperLimit,
                    FixedFee = request.FixedFee,
                    OverLimitPercentage = request.OverLimitPercentage,
                    EmploymentSubsidyAmount = request.EmploymentSubsidyAmount,
                    Notes = request.Notes ?? string.Empty,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user ?? "SYSTEM"
                };
                _dbContext.TaxWithholdingBracketRecords.Add(existing);
            }

            _dbContext.PayrollFiscalAuditLogs.Add(new PayrollFiscalAuditLog
            {
                CompanyId = companyId,
                ActionType = "UPSERT_TAX_BRACKET",
                EntityAffected = "TaxWithholdingBracketRecord",
                EntityId = existing.Id,
                Description = $"Rango {request.BracketType} {request.Periodicity} Límite: {request.LowerLimit} a {request.UpperLimit} cuota {request.FixedFee}.",
                PerformedByUser = user ?? "SYSTEM"
            });

            await _dbContext.SaveChangesAsync(ct);

            return new TaxWithholdingBracketDto(
                existing.Id,
                existing.CompanyId,
                existing.FiscalYear,
                existing.BracketType,
                existing.Periodicity,
                existing.LowerLimit,
                existing.UpperLimit,
                existing.FixedFee,
                existing.OverLimitPercentage,
                existing.EmploymentSubsidyAmount,
                existing.IsActive,
                existing.Notes
            );
        }

        public async Task<List<SocialSecurityRateDto>> GetSocialSecurityRatesAsync(int companyId, int fiscalYear, CancellationToken ct = default)
        {

            var records = await _dbContext.SocialSecurityContributionRateRules
                .Where(r => r.CompanyId == companyId && r.FiscalYear == fiscalYear && r.IsActive)
                .OrderBy(r => r.InsuranceBranchCode)
                .ToListAsync(ct);

            return records.Select(r => new SocialSecurityRateDto(
                r.Id,
                r.CompanyId,
                r.FiscalYear,
                r.InsuranceBranchCode,
                r.InsuranceBranchName,
                r.EmployerRatePercentage,
                r.EmployeeRatePercentage,
                r.TotalRatePercentage,
                r.ExemptUmasThreshold,
                r.AppliesRiskClass,
                r.RiskClassLevel,
                r.RiskPremiumRate,
                r.EffectiveDateUtc,
                r.IsActive
            )).ToList();
        }

        public async Task<SocialSecurityRateDto> UpdateSocialSecurityRateAsync(int companyId, int rateId, UpdateSocialSecurityRateRequest request, string? user, CancellationToken ct = default)
        {
            var rate = await _dbContext.SocialSecurityContributionRateRules
                .FirstOrDefaultAsync(r => r.Id == rateId && r.CompanyId == companyId, ct);

            if (rate == null)
                throw new InvalidOperationException($"No se encontró la tasa de seguridad social con ID {rateId}.");

            rate.EmployerRatePercentage = request.EmployerRatePercentage;
            rate.EmployeeRatePercentage = request.EmployeeRatePercentage;
            rate.RiskPremiumRate = request.RiskPremiumRate;
            rate.UpdatedAtUtc = DateTime.UtcNow;
            rate.UpdatedBy = user ?? "SYSTEM";

            _dbContext.PayrollFiscalAuditLogs.Add(new PayrollFiscalAuditLog
            {
                CompanyId = companyId,
                ActionType = "UPDATE_IMSS_RATE",
                EntityAffected = "SocialSecurityContributionRateRule",
                EntityId = rate.Id,
                Description = $"Actualizada tasa IMSS {rate.InsuranceBranchCode}: Patronal {request.EmployerRatePercentage}%, Obrera {request.EmployeeRatePercentage}%.",
                PerformedByUser = user ?? "SYSTEM"
            });

            await _dbContext.SaveChangesAsync(ct);

            return new SocialSecurityRateDto(
                rate.Id,
                rate.CompanyId,
                rate.FiscalYear,
                rate.InsuranceBranchCode,
                rate.InsuranceBranchName,
                rate.EmployerRatePercentage,
                rate.EmployeeRatePercentage,
                rate.TotalRatePercentage,
                rate.ExemptUmasThreshold,
                rate.AppliesRiskClass,
                rate.RiskClassLevel,
                rate.RiskPremiumRate,
                rate.EffectiveDateUtc,
                rate.IsActive
            );
        }
    }
}
