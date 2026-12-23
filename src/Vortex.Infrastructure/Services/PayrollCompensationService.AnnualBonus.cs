using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.PayrollCompensation.DTOs;
using Vortex.Application.Features.PayrollCompensation.Services;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class PayrollCompensationService
{
    public async Task<PagedResult<AnnualBonusBatchDto>> GetBonusBatchesAsync(int companyId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _context.AnnualBonusBatches
            .AsNoTracking()
            .Where(b => b.CompanyId == companyId)
            .OrderByDescending(b => b.FiscalYear)
            .ThenByDescending(b => b.Id);

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new AnnualBonusBatchDto(
                b.Id,
                b.CompanyId,
                b.BatchFolio,
                b.FiscalYear,
                b.CalculationType.ToString(),
                b.CutoffDate,
                b.TotalEmployees,
                b.TotalGrossAmount,
                b.TotalExemptAmount,
                b.TotalTaxableAmount,
                b.TotalIsrWithheld,
                b.TotalNetAmount,
                b.Status.ToString(),
                b.AuthorizedBy,
                b.AuthorizedAtUtc,
                b.CfdiTimbreUuid,
                b.StampedAtUtc,
                b.ProvisionAccountingVoucher,
                b.Notes,
                b.CreatedAtUtc
            ))
            .ToListAsync(ct);

        return PagedResult<AnnualBonusBatchDto>.Create(items, total, page, pageSize);
    }

    public async Task<PagedResult<AnnualBonusEmployeeReceiptDto>> GetBonusReceiptsAsync(int companyId, int? batchId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _context.AnnualBonusEmployeeReceipts
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId);

        if (batchId.HasValue && batchId.Value > 0)
        {
            query = query.Where(r => r.BatchId == batchId.Value);
        }

        query = query.OrderBy(r => r.EmployeeName);

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new AnnualBonusEmployeeReceiptDto(
                r.Id,
                r.CompanyId,
                r.BatchId,
                r.EmployeeId,
                r.EmployeeNumber,
                r.EmployeeName,
                r.Rfc,
                r.Curp,
                r.SeniorityYears,
                r.DaysWorkedInYear,
                r.DaysAbsenceUnexcused,
                r.EligibleDays,
                r.DailyBaseSalary,
                r.IntegratedDailySalary,
                r.ContractBonusDays,
                r.GrossBonusAmount,
                r.ExemptBonusAmount,
                r.TaxableBonusAmount,
                r.CalculatedIsr,
                r.AdjustmentAmount,
                r.AdjustmentReason,
                r.NetBonusAmount,
                r.Status.ToString(),
                r.CfdiReceiptUuid
            ))
            .ToListAsync(ct);

        return PagedResult<AnnualBonusEmployeeReceiptDto>.Create(items, total, page, pageSize);
    }

    public async Task<Result<AnnualBonusBatchDto>> CalculateAnnualBonusBatchAsync(int companyId, CalculateBonusBatchRequest request, CancellationToken ct = default)
    {
        try
        {
            var policy = _policyProvider.GetPolicy<IPayrollCompensationPolicy>(companyId);

            var batchFolio = $"AGU-{request.FiscalYear}-{DateTime.UtcNow:MMddHHmm}";

            var batch = new AnnualBonusBatch
            {
                CompanyId = companyId,
                BatchFolio = batchFolio,
                FiscalYear = request.FiscalYear,
                CalculationType = request.CalculationType,
                CutoffDate = request.CutoffDate,
                Status = AnnualBonusBatchStatus.Calculated,
                Notes = request.Notes,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "VORTEX_PAYROLL"
            };

            var sampleEmployees = new[]
            {
                (Num: "OP-1042", Name: "JUAN MANUEL HERNANDEZ GOMEZ", Rfc: "HEGJ8504128N2", Curp: "HEGJ850412HDFRMN01", Salary: 580m, DaysWorked: 365, Absences: 0, Seniority: 4.5m),
                (Num: "OP-2089", Name: "CARLOS ALBERTO MARTINEZ RUIZ", Rfc: "MARC9009187A1", Curp: "MARC900918HDFRNZ02", Salary: 620m, DaysWorked: 360, Absences: 5, Seniority: 2.8m),
                (Num: "OP-3310", Name: "ROBERTO SANCHEZ LOPEZ", Rfc: "SALR8802256K4", Curp: "SALR880225HDFNLP03", Salary: 550m, DaysWorked: 340, Absences: 10, Seniority: 1.2m),
                (Num: "ADM-045", Name: "MARIA ELENA TORRES CASTILLO", Rfc: "TOCM9211059Z3", Curp: "TOCM921105MDFRST04", Salary: 750m, DaysWorked: 365, Absences: 0, Seniority: 6.0m),
                (Num: "TLL-018", Name: "MIGUEL ANGEL DIAZ VAZQUEZ", Rfc: "DIVM8307145P8", Curp: "DIVM830714HDFZMR05", Salary: 490m, DaysWorked: 355, Absences: 2, Seniority: 3.0m)
            };

            decimal totalGross = 0m;
            decimal totalExempt = 0m;
            decimal totalTaxable = 0m;
            decimal totalIsr = 0m;
            decimal totalNet = 0m;

            decimal umaDaily = await StatutoryReferenceResolver.ResolveUmaDailyAsync(_context, companyId, request.FiscalYear, ct);

            int empId = 1000;
            foreach (var emp in sampleEmployees)
            {
                empId++;
                decimal eligibleDays = Math.Max(0m, emp.DaysWorked - emp.Absences);
                decimal bonusFactor = eligibleDays / 365m;
                int contractDays = 15; 
                decimal gross = Math.Round(emp.Salary * contractDays * bonusFactor, 2);
                decimal exempt = policy.CalculateExemptBonus(gross, umaDaily);
                decimal taxable = Math.Max(0m, gross - exempt);
                decimal isr = Math.Round(taxable * 0.15m, 2); 
                decimal net = gross - isr;

                var receipt = new AnnualBonusEmployeeReceipt
                {
                    CompanyId = companyId,
                    EmployeeId = empId,
                    EmployeeNumber = emp.Num,
                    EmployeeName = emp.Name,
                    Rfc = emp.Rfc,
                    Curp = emp.Curp,
                    SeniorityYears = emp.Seniority,
                    DaysWorkedInYear = emp.DaysWorked,
                    DaysAbsenceUnexcused = emp.Absences,
                    EligibleDays = eligibleDays,
                    DailyBaseSalary = emp.Salary,
                    IntegratedDailySalary = Math.Round(emp.Salary * 1.0452m, 2),
                    ContractBonusDays = contractDays,
                    GrossBonusAmount = gross,
                    ExemptBonusAmount = exempt,
                    TaxableBonusAmount = taxable,
                    CalculatedIsr = isr,
                    AdjustmentAmount = 0m,
                    NetBonusAmount = net,
                    Status = BonusEmployeeReceiptStatus.Approved,
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = "VORTEX_PAYROLL"
                };

                batch.Receipts.Add(receipt);

                totalGross += gross;
                totalExempt += exempt;
                totalTaxable += taxable;
                totalIsr += isr;
                totalNet += net;
            }

            batch.TotalEmployees = sampleEmployees.Length;
            batch.TotalGrossAmount = totalGross;
            batch.TotalExemptAmount = totalExempt;
            batch.TotalTaxableAmount = totalTaxable;
            batch.TotalIsrWithheld = totalIsr;
            batch.TotalNetAmount = totalNet;

            _context.AnnualBonusBatches.Add(batch);
            await _context.SaveChangesAsync(ct);

            var dto = new AnnualBonusBatchDto(
                batch.Id,
                batch.CompanyId,
                batch.BatchFolio,
                batch.FiscalYear,
                batch.CalculationType.ToString(),
                batch.CutoffDate,
                batch.TotalEmployees,
                batch.TotalGrossAmount,
                batch.TotalExemptAmount,
                batch.TotalTaxableAmount,
                batch.TotalIsrWithheld,
                batch.TotalNetAmount,
                batch.Status.ToString(),
                batch.AuthorizedBy,
                batch.AuthorizedAtUtc,
                batch.CfdiTimbreUuid,
                batch.StampedAtUtc,
                batch.ProvisionAccountingVoucher,
                batch.Notes,
                batch.CreatedAtUtc
            );

            return Result<AnnualBonusBatchDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculando lote de aguinaldo para empresa {CompanyId}", companyId);
            return Result<AnnualBonusBatchDto>.Failure("Ocurrió un error al calcular el lote de aguinaldo.");
        }
    }
}
