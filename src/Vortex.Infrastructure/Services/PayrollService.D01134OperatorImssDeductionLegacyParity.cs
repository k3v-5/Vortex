// —————————————————————————————————————————————————————————————————————————————
// <copyright file="PayrollService.D01134OperatorImssDeductionLegacyParity.cs" company="Vortex">
// Copyright (c) Vortex. All rights reserved.
// </copyright>
// —————————————————————————————————————————————————————————————————————————————

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services
{
    public partial class PayrollService
    {
        // =========================================================================
        // L691: brwCalculoDeduccionSeguroSocialAnualOperador.aspx
        // =========================================================================

        public async Task<Result<List<OperatorAnnualImssDeductionDto>>> GetOperatorAnnualImssDeductionsAsync(
            OperatorAnnualImssFilterRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var query = _dbContext.OperatorAnnualImssDeductionRecords
                    .AsNoTracking()
                    .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId);

                if (request.FiscalYear.HasValue && request.FiscalYear.Value > 0)
                {
                    query = query.Where(x => x.FiscalYear == request.FiscalYear.Value);
                }

                if (request.EmployeeId.HasValue && request.EmployeeId.Value > 0)
                {
                    query = query.Where(x => x.EmployeeId == request.EmployeeId.Value);
                }

                if (!string.IsNullOrWhiteSpace(request.SettlementStatus))
                {
                    var cleanStatus = request.SettlementStatus.Trim().ToUpperInvariant();
                    query = query.Where(x => x.SettlementStatus == cleanStatus);
                }

                var items = await query
                    .OrderBy(x => x.EmployeeCode)
                    .ThenByDescending(x => x.FiscalYear)
                    .Select(x => new OperatorAnnualImssDeductionDto(
                        x.Id,
                        x.CompanyId,
                        x.FiscalYear,
                        x.EmployeeId,
                        x.EmployeeCode,
                        x.EmployeeName,
                        x.Nss,
                        x.Curp,
                        x.Rfc,
                        x.DailyIntegratedSalary,
                        x.TotalAnnualGrossWages,
                        x.ImssEmployeeCalculatedDeduction,
                        x.ImssEmployeeRetainedAmount,
                        x.ImssEmployerContributionAmount,
                        x.DeductionDifferenceAdjustment,
                        x.SettlementStatus,
                        x.SettlementNotes,
                        x.CalculatedAtUtc,
                        x.CalculatedBy
                    ))
                    .ToListAsync(ct);

                return Result<List<OperatorAnnualImssDeductionDto>>.Success(items);
            }
            catch (Exception)
            {
                return Result<List<OperatorAnnualImssDeductionDto>>.Failure("Ocurrió un error al consultar las deducciones anuales de IMSS.");
            }
        }

        public async Task<Result<OperatorAnnualImssDeductionDto>> CalculateOperatorAnnualImssDeductionAsync(
            CalculateOperatorAnnualImssDeductionRequest request,
            CancellationToken ct = default)
        {
            try
            {
                // Statutory IMSS employee quota rate approx 2.775% of gross integrated salary capped at statutory limit
                decimal calculatedEmployeeQuota = Math.Round(request.TotalAnnualGrossWages * 0.02775m, 4);
                // Statutory IMSS employer contribution rate approx 18.5%
                decimal calculatedEmployerQuota = Math.Round(request.TotalAnnualGrossWages * 0.1850m, 4);
                decimal diffAdjustment = Math.Round(calculatedEmployeeQuota - request.ImssEmployeeRetainedAmount, 4);

                var record = await _dbContext.OperatorAnnualImssDeductionRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.FiscalYear == request.FiscalYear && x.EmployeeId == request.EmployeeId, ct);

                if (record == null)
                {
                    record = new OperatorAnnualImssDeductionRecord
                    {
                        CompanyId = request.CompanyId,
                        FiscalYear = request.FiscalYear,
                        EmployeeId = request.EmployeeId,
                        CreatedAtUtc = DateTime.UtcNow,
                        CreatedBy = _tenantContext.CurrentUser ?? "SYSTEM"
                    };
                    _dbContext.OperatorAnnualImssDeductionRecords.Add(record);
                }

                record.EmployeeCode = request.EmployeeCode.Trim();
                record.EmployeeName = request.EmployeeName.Trim();
                record.Nss = request.Nss.Trim();
                record.Curp = request.Curp.Trim();
                record.Rfc = request.Rfc.Trim();
                record.DailyIntegratedSalary = request.DailyIntegratedSalary;
                record.TotalAnnualGrossWages = request.TotalAnnualGrossWages;
                record.ImssEmployeeCalculatedDeduction = calculatedEmployeeQuota;
                record.ImssEmployeeRetainedAmount = request.ImssEmployeeRetainedAmount;
                record.ImssEmployerContributionAmount = calculatedEmployerQuota;
                record.DeductionDifferenceAdjustment = diffAdjustment;
                record.SettlementStatus = "CALCULADO";
                record.SettlementNotes = request.SettlementNotes;
                record.CalculatedAtUtc = DateTime.UtcNow;
                record.CalculatedBy = _tenantContext.CurrentUser ?? "SYSTEM";
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

                await _dbContext.SaveChangesAsync(ct);

                var dto = new OperatorAnnualImssDeductionDto(
                    record.Id,
                    record.CompanyId,
                    record.FiscalYear,
                    record.EmployeeId,
                    record.EmployeeCode,
                    record.EmployeeName,
                    record.Nss,
                    record.Curp,
                    record.Rfc,
                    record.DailyIntegratedSalary,
                    record.TotalAnnualGrossWages,
                    record.ImssEmployeeCalculatedDeduction,
                    record.ImssEmployeeRetainedAmount,
                    record.ImssEmployerContributionAmount,
                    record.DeductionDifferenceAdjustment,
                    record.SettlementStatus,
                    record.SettlementNotes,
                    record.CalculatedAtUtc,
                    record.CalculatedBy
                );

                return Result<OperatorAnnualImssDeductionDto>.Success(dto);
            }
            catch (Exception)
            {
                return Result<OperatorAnnualImssDeductionDto>.Failure("Ocurrió un error al calcular la deducción anual de IMSS.");
            }
        }

        public async Task<Result<bool>> ApplyOperatorAnnualImssSettlementAsync(
            ApplyOperatorAnnualImssSettlementRequest request,
            CancellationToken ct = default)
        {
            try
            {
                var record = await _dbContext.OperatorAnnualImssDeductionRecords
                    .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.RecordId, ct);

                if (record == null)
                {
                    return Result<bool>.Failure($"No se encontró registro de deducción IMSS con ID {request.RecordId}.");
                }

                record.SettlementStatus = request.SettlementStatus.Trim().ToUpperInvariant();
                if (!string.IsNullOrWhiteSpace(request.SettlementNotes))
                {
                    record.SettlementNotes = request.SettlementNotes.Trim();
                }
                record.UpdatedAtUtc = DateTime.UtcNow;
                record.UpdatedBy = _tenantContext.CurrentUser ?? "SYSTEM";

                await _dbContext.SaveChangesAsync(ct);
                return Result<bool>.Success(true);
            }
            catch (Exception)
            {
                return Result<bool>.Failure("Ocurrió un error al aplicar la liquidación de la deducción IMSS.");
            }
        }
    }
}
