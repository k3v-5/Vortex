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
        public async Task<List<BimonthlyVariableSbcDto>> GetBimonthlyVariabilityRecordsAsync(int companyId, int fiscalYear, int? bimesterNumber, CancellationToken ct = default)
        {

            var query = _dbContext.BimonthlyVariableSbcRecords
                .Where(v => v.CompanyId == companyId && v.FiscalYear == fiscalYear);

            if (bimesterNumber.HasValue)
                query = query.Where(v => v.BimesterNumber == bimesterNumber.Value);

            var list = await query.OrderBy(v => v.EmployeeNumber).ToListAsync(ct);

            return list.Select(v => new BimonthlyVariableSbcDto(
                v.Id,
                v.CompanyId,
                v.FiscalYear,
                v.BimesterNumber,
                v.BimesterName,
                v.EmployeeId,
                v.EmployeeNumber,
                v.EmployeeFullName,
                v.JobTitle,
                v.SocialSecurityNumberNss,
                v.FixedDailyWage,
                v.TotalVariablePerceptionsInBimester,
                v.DaysWorkedInBimester,
                v.DailyVariableSbc,
                v.IntegrationFactorApplied,
                v.PreviousIntegratedSbc,
                v.NewIntegratedSbc,
                v.EffectiveDateFromUtc,
                v.Status,
                v.Notes
            )).ToList();
        }

        public async Task<List<BimonthlyVariableSbcDto>> CalculateBimonthlyVariabilityAsync(int companyId, CalculateBimonthlyVariabilityRequest request, string? user, CancellationToken ct = default)
        {

            var query = _dbContext.BimonthlyVariableSbcRecords
                .Where(v => v.CompanyId == companyId && v.FiscalYear == request.FiscalYear && v.BimesterNumber == request.BimesterNumber);

            if (request.EmployeeIds != null && request.EmployeeIds.Any())
                query = query.Where(v => request.EmployeeIds.Contains(v.EmployeeId));

            var records = await query.ToListAsync(ct);

            foreach (var rec in records)
            {
                if (rec.DaysWorkedInBimester > 0)
                {
                    rec.DailyVariableSbc = Math.Round(rec.TotalVariablePerceptionsInBimester / rec.DaysWorkedInBimester, 2);
                }
                var fixedIntegrated = Math.Round(rec.FixedDailyWage * rec.IntegrationFactorApplied, 2);
                rec.NewIntegratedSbc = fixedIntegrated + rec.DailyVariableSbc;
                rec.Status = "Calculated";
                rec.UpdatedAtUtc = DateTime.UtcNow;
                rec.UpdatedBy = user ?? "SYSTEM";
            }

            _dbContext.PayrollFiscalAuditLogs.Add(new PayrollFiscalAuditLog
            {
                CompanyId = companyId,
                ActionType = "CALCULATE_BIMONTHLY_VARIABILITY",
                EntityAffected = "BimonthlyVariableSbcRecord",
                EntityId = request.BimesterNumber,
                Description = $"Cálculo de variabilidad bimestral #{request.BimesterNumber} para {records.Count} trabajadores.",
                PerformedByUser = user ?? "SYSTEM"
            });

            await _dbContext.SaveChangesAsync(ct);

            return records.Select(v => new BimonthlyVariableSbcDto(
                v.Id,
                v.CompanyId,
                v.FiscalYear,
                v.BimesterNumber,
                v.BimesterName,
                v.EmployeeId,
                v.EmployeeNumber,
                v.EmployeeFullName,
                v.JobTitle,
                v.SocialSecurityNumberNss,
                v.FixedDailyWage,
                v.TotalVariablePerceptionsInBimester,
                v.DaysWorkedInBimester,
                v.DailyVariableSbc,
                v.IntegrationFactorApplied,
                v.PreviousIntegratedSbc,
                v.NewIntegratedSbc,
                v.EffectiveDateFromUtc,
                v.Status,
                v.Notes
            )).ToList();
        }

        public async Task<int> ApplyBimonthlySbcAsync(int companyId, ApplyBimonthlySbcRequest request, string? user, CancellationToken ct = default)
        {
            var policy = GetPolicy(companyId);

            var records = await _dbContext.BimonthlyVariableSbcRecords
                .Where(v => v.CompanyId == companyId && request.BimesterRecordIds.Contains(v.Id))
                .ToListAsync(ct);

            int appliedCount = 0;
            foreach (var rec in records)
            {
                var validation = policy.ValidateSbcChange(rec.PreviousIntegratedSbc, rec.NewIntegratedSbc, request.CryptoToken);
                if (!validation.IsValid)
                {
                    throw new InvalidOperationException($"Error de validación política para trabajador {rec.EmployeeFullName}: {validation.Message}");
                }

                rec.Status = "Applied";
                rec.UpdatedAtUtc = DateTime.UtcNow;
                rec.UpdatedBy = user ?? "SYSTEM";
                appliedCount++;

                var suaMov = new SuaAffiliationMovementRecord
                {
                    CompanyId = companyId,
                    MovementBatchFolio = $"SUA-VAR-{rec.FiscalYear}-B{rec.BimesterNumber}",
                    EmployeeId = rec.EmployeeId,
                    SocialSecurityNumberNss = rec.SocialSecurityNumberNss,
                    Curp = "CURP" + rec.SocialSecurityNumberNss.PadRight(14, '0'),
                    Rfc = "RFC" + rec.SocialSecurityNumberNss.Substring(0, Math.Min(10, rec.SocialSecurityNumberNss.Length)),
                    EmployeeFullName = rec.EmployeeFullName,
                    MovementTypeCode = "08",
                    MovementTypeDescription = "Modificación Salario por Variabilidad",
                    MovementDateUtc = rec.EffectiveDateFromUtc,
                    IntegratedDailySalarySbc = rec.NewIntegratedSbc,
                    ExportStatus = "Pending",
                    FormattedSuaLayoutLine = $"{rec.SocialSecurityNumberNss.PadRight(11)}08{rec.EffectiveDateFromUtc:ddMMyyyy}{rec.NewIntegratedSbc:00000.00}".Replace(".", ""),
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = user ?? "SYSTEM"
                };
                _dbContext.SuaAffiliationMovementRecords.Add(suaMov);
            }

            _dbContext.PayrollFiscalAuditLogs.Add(new PayrollFiscalAuditLog
            {
                CompanyId = companyId,
                ActionType = "APPLY_BIMONTHLY_SBC",
                EntityAffected = "BimonthlyVariableSbcRecord",
                EntityId = appliedCount,
                Description = $"Aplicación definitiva de SBC variable para {appliedCount} trabajadores con generación de movimientos SUA.",
                PerformedByUser = user ?? "SYSTEM"
            });

            await _dbContext.SaveChangesAsync(ct);
            return appliedCount;
        }
    }
}
