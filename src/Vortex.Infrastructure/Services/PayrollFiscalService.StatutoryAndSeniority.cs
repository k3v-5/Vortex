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
        public async Task<List<CanacarTariffDto>> GetCanacarTariffsAsync(int companyId, int fiscalYear, CancellationToken ct = default)
        {

            var tariffs = await _dbContext.CanacarSbcAgreementTariffs
                .Where(t => t.CompanyId == companyId && t.FiscalYear == fiscalYear && t.IsActive)
                .OrderBy(t => t.OperatorCategoryCode)
                .ToListAsync(ct);

            return tariffs.Select(t => new CanacarTariffDto(
                t.Id,
                t.CompanyId,
                t.FiscalYear,
                t.OperatorCategoryCode,
                t.OperatorCategoryName,
                t.BaseAgreedSbcDaily,
                t.PerKmCompensationRate,
                t.LocalTripFactorBonus,
                t.UmasCapMultiplier,
                t.AgreementOfficialFolio
            )).ToList();
        }

        public async Task<List<StatutoryReferenceDto>> GetStatutoryReferencesAsync(int companyId, int fiscalYear, CancellationToken ct = default)
        {

            var refs = await _dbContext.StatutoryReferenceValues
                .Where(r => r.CompanyId == companyId && r.FiscalYear == fiscalYear && r.IsActive)
                .OrderBy(r => r.ReferenceTypeCode)
                .ToListAsync(ct);

            return refs.Select(r => new StatutoryReferenceDto(
                r.Id,
                r.CompanyId,
                r.FiscalYear,
                r.ReferenceTypeCode,
                r.ReferenceName,
                r.DailyAmount,
                r.MonthlyAmount,
                r.AnnualAmount,
                r.EffectiveDateUtc,
                r.PublishedGazetteOfficialSource
            )).ToList();
        }

        public async Task<StatutoryReferenceDto> UpsertStatutoryReferenceAsync(int companyId, UpsertStatutoryReferenceRequest request, string? user, CancellationToken ct = default)
        {
            var existing = await _dbContext.StatutoryReferenceValues
                .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.FiscalYear == request.FiscalYear && r.ReferenceTypeCode == request.ReferenceTypeCode, ct);

            if (existing != null)
            {
                existing.DailyAmount = request.DailyAmount;
                existing.MonthlyAmount = request.MonthlyAmount;
                existing.AnnualAmount = request.AnnualAmount;
                existing.EffectiveDateUtc = request.EffectiveDateUtc;
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = user ?? "SYSTEM";
            }
            else
            {
                existing = new StatutoryReferenceValue
                {
                    CompanyId = companyId,
                    FiscalYear = request.FiscalYear,
                    ReferenceTypeCode = request.ReferenceTypeCode,
                    ReferenceName = request.ReferenceName,
                    DailyAmount = request.DailyAmount,
                    MonthlyAmount = request.MonthlyAmount,
                    AnnualAmount = request.AnnualAmount,
                    EffectiveDateUtc = request.EffectiveDateUtc,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user ?? "SYSTEM"
                };
                _dbContext.StatutoryReferenceValues.Add(existing);
            }

            _dbContext.PayrollFiscalAuditLogs.Add(new PayrollFiscalAuditLog
            {
                CompanyId = companyId,
                ActionType = "UPSERT_STATUTORY_REFERENCE",
                EntityAffected = "StatutoryReferenceValue",
                EntityId = existing.Id,
                Description = $"Referencia legal {request.ReferenceTypeCode} {request.FiscalYear} actualizada: ${request.DailyAmount:N2} MXN diario.",
                PerformedByUser = user ?? "SYSTEM"
            });

            await _dbContext.SaveChangesAsync(ct);

            return new StatutoryReferenceDto(
                existing.Id,
                existing.CompanyId,
                existing.FiscalYear,
                existing.ReferenceTypeCode,
                existing.ReferenceName,
                existing.DailyAmount,
                existing.MonthlyAmount,
                existing.AnnualAmount,
                existing.EffectiveDateUtc,
                existing.PublishedGazetteOfficialSource
            );
        }

        public async Task<List<SeniorityFactorDto>> GetSeniorityFactorsAsync(int companyId, int fiscalYear, CancellationToken ct = default)
        {

            var factors = await _dbContext.SeniorityIntegrationFactorRules
                .Where(f => f.CompanyId == companyId && f.FiscalYear == fiscalYear && f.IsActive)
                .OrderBy(f => f.SeniorityYears)
                .ToListAsync(ct);

            return factors.Select(f => new SeniorityFactorDto(
                f.Id,
                f.SeniorityYears,
                f.VacationDays,
                f.VacationPremiumPercentage,
                f.YearEndBonusDays,
                f.IntegrationFactor,
                f.FiscalYear
            )).ToList();
        }
    }
}
