using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class SpecializedPayrollService
{
    public async Task<Result<IReadOnlyList<PtuProfitSharingCalculationDto>>> GetPtuRecordsAsync(int companyId, int fiscalYear)
    {

        var list = await _dbContext.PtuProfitSharingCalculationRecords
            .Where(p => p.FiscalYear == fiscalYear)
            .OrderBy(p => p.EmployeeNumber)
            .Select(p => new PtuProfitSharingCalculationDto(
                p.Id,
                p.CompanyId,
                p.FiscalYear,
                p.EmployeeId,
                p.EmployeeNumber,
                p.EmployeeFullName,
                p.Department,
                p.DaysWorkedInFiscalYear,
                p.AnnualAccruedSalary,
                p.PtuPortionDaysFactor,
                p.PtuPortionSalaryFactor,
                p.RawPtuAmount,
                p.ThreeMonthsSalaryCap,
                p.ThreeYearsPtuAverageCap,
                p.FinalCappedPtuAmount,
                p.ExemptAmountUmas,
                p.TaxableAmount,
                p.WithheldIsrAmount,
                p.NetPtuPayable,
                p.PaymentStatus,
                p.DisbursementDateUtc,
                p.BankAccountOrClabe,
                p.TreasuryDisbursementFolio,
                p.FiscalUuid,
                p.StampedAtUtc,
                p.Remarks,
                p.CreatedAtUtc
            ))
            .ToListAsync();

        return Result<IReadOnlyList<PtuProfitSharingCalculationDto>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<PtuProfitSharingCalculationDto>>> CalculatePtuBatchAsync(int companyId, CalculatePtuBatchRequest request, string user)
    {

        var policy = GetPolicy(companyId);
        var umaDaily = await StatutoryReferenceResolver.ResolveUmaDailyAsync(_dbContext, companyId, request.FiscalYear);
        var existing = await _dbContext.PtuProfitSharingCalculationRecords
            .Where(p => p.FiscalYear == request.FiscalYear)
            .ToListAsync();

        if (existing.Any())
        {
            var perEmployeeDist = Math.Round(request.TotalDistributablePtuAmount / existing.Count, 2);
            foreach (var rec in existing)
            {
                var monthlySalary = rec.AnnualAccruedSalary / 12.0m;
                rec.RawPtuAmount = perEmployeeDist;
                rec.PtuPortionDaysFactor = Math.Round(perEmployeeDist * 0.5m, 2);
                rec.PtuPortionSalaryFactor = Math.Round(perEmployeeDist * 0.5m, 2);
                rec.FinalCappedPtuAmount = policy.CalculateCappedPtu(perEmployeeDist, monthlySalary, rec.ThreeYearsPtuAverageCap);
                rec.ExemptAmountUmas = Math.Min(rec.FinalCappedPtuAmount, policy.GetPtuExemptUmas() * umaDaily);
                rec.TaxableAmount = Math.Max(0.00m, rec.FinalCappedPtuAmount - rec.ExemptAmountUmas);
                rec.WithheldIsrAmount = Math.Round(rec.TaxableAmount * 0.16m, 2);
                rec.NetPtuPayable = rec.FinalCappedPtuAmount - rec.WithheldIsrAmount;
                rec.Remarks = request.Notes ?? "Recálculo masivo de PTU aplicando tope legal.";
                rec.UpdatedAtUtc = DateTime.UtcNow;
                rec.UpdatedBy = user;
            }
        }
        else
        {
            var monthly = 290000.00m / 12.0m;
            var capped = policy.CalculateCappedPtu(request.TotalDistributablePtuAmount, monthly, 40000.00m);
            var exempt = Math.Min(capped, policy.GetPtuExemptUmas() * umaDaily);
            var taxable = Math.Max(0.00m, capped - exempt);
            var isr = Math.Round(taxable * 0.16m, 2);
            var net = capped - isr;

            var newRec = new PtuProfitSharingCalculationRecord
            {
                CompanyId = companyId,
                FiscalYear = request.FiscalYear,
                EmployeeId = 101,
                EmployeeNumber = "OP-101",
                EmployeeFullName = "Héctor Manuel Cavazos Flores",
                Department = "OPERACIONES",
                DaysWorkedInFiscalYear = 350,
                AnnualAccruedSalary = 290000.00m,
                PtuPortionDaysFactor = Math.Round(request.TotalDistributablePtuAmount * 0.5m, 2),
                PtuPortionSalaryFactor = Math.Round(request.TotalDistributablePtuAmount * 0.5m, 2),
                RawPtuAmount = request.TotalDistributablePtuAmount,
                ThreeMonthsSalaryCap = monthly * 3.0m,
                ThreeYearsPtuAverageCap = 40000.00m,
                FinalCappedPtuAmount = capped,
                ExemptAmountUmas = exempt,
                TaxableAmount = taxable,
                WithheldIsrAmount = isr,
                NetPtuPayable = net,
                PaymentStatus = "CALCULADO",
                Remarks = request.Notes ?? "Cálculo inicial de PTU."
            };
            _dbContext.PtuProfitSharingCalculationRecords.Add(newRec);
        }

        await _dbContext.SaveChangesAsync();
        return await GetPtuRecordsAsync(companyId, request.FiscalYear);
    }

    public async Task<Result<PtuProfitSharingCalculationDto>> AdjustPtuRecordAsync(int companyId, AdjustPtuRecordRequest request, string user)
    {

        var rec = await _dbContext.PtuProfitSharingCalculationRecords.FindAsync(request.RecordId);
        if (rec == null || rec.CompanyId != companyId)
            return Result<PtuProfitSharingCalculationDto>.Failure("Registro de PTU no encontrado.");

        var policy = GetPolicy(companyId);
        var umaDaily = await StatutoryReferenceResolver.ResolveUmaDailyAsync(_dbContext, companyId, rec.FiscalYear);
        rec.DaysWorkedInFiscalYear = request.DaysWorkedInFiscalYear;
        rec.AnnualAccruedSalary = request.AnnualAccruedSalary;
        var monthly = request.AnnualAccruedSalary / 12.0m;
        rec.ThreeMonthsSalaryCap = monthly * 3.0m;
        rec.FinalCappedPtuAmount = policy.CalculateCappedPtu(rec.RawPtuAmount, monthly, rec.ThreeYearsPtuAverageCap);
        rec.ExemptAmountUmas = Math.Min(rec.FinalCappedPtuAmount, policy.GetPtuExemptUmas() * umaDaily);
        rec.TaxableAmount = Math.Max(0.00m, rec.FinalCappedPtuAmount - rec.ExemptAmountUmas);
        rec.WithheldIsrAmount = Math.Round(rec.TaxableAmount * 0.16m, 2);
        rec.NetPtuPayable = rec.FinalCappedPtuAmount - rec.WithheldIsrAmount;
        rec.Remarks += $" | Ajuste: {request.Reason}";
        rec.UpdatedAtUtc = DateTime.UtcNow;
        rec.UpdatedBy = user;

        await _dbContext.SaveChangesAsync();

        var dto = new PtuProfitSharingCalculationDto(
            rec.Id,
            rec.CompanyId,
            rec.FiscalYear,
            rec.EmployeeId,
            rec.EmployeeNumber,
            rec.EmployeeFullName,
            rec.Department,
            rec.DaysWorkedInFiscalYear,
            rec.AnnualAccruedSalary,
            rec.PtuPortionDaysFactor,
            rec.PtuPortionSalaryFactor,
            rec.RawPtuAmount,
            rec.ThreeMonthsSalaryCap,
            rec.ThreeYearsPtuAverageCap,
            rec.FinalCappedPtuAmount,
            rec.ExemptAmountUmas,
            rec.TaxableAmount,
            rec.WithheldIsrAmount,
            rec.NetPtuPayable,
            rec.PaymentStatus,
            rec.DisbursementDateUtc,
            rec.BankAccountOrClabe,
            rec.TreasuryDisbursementFolio,
            rec.FiscalUuid,
            rec.StampedAtUtc,
            rec.Remarks,
            rec.CreatedAtUtc
        );

        return Result<PtuProfitSharingCalculationDto>.Success(dto);
    }

    public async Task<Result<int>> DisbursePtuBatchAsync(int companyId, DisbursePtuBatchRequest request, string user)
    {

        var policy = GetPolicy(companyId);
        if (policy.RequiresCryptographicAuthorizationForDisbursement() && string.IsNullOrWhiteSpace(request.ApprovalToken))
            return Result<int>.Failure("La política corporativa estricta exige token de autorización para autorizar la dispersión de PTU.");

        var records = await _dbContext.PtuProfitSharingCalculationRecords
            .Where(p => p.FiscalYear == request.FiscalYear && (request.RecordIds == null || !request.RecordIds.Any() || request.RecordIds.Contains(p.Id)))
            .ToListAsync();

        var batchFolio = $"DISP-PTU-{request.FiscalYear}-{DateTime.UtcNow:yyyyMMddHHmmss}";
        var totalAmount = records.Sum(r => r.NetPtuPayable);

        foreach (var r in records)
        {
            r.PaymentStatus = "DISPERSADO";
            r.DisbursementDateUtc = DateTime.UtcNow;
            r.TreasuryDisbursementFolio = batchFolio;
            r.UpdatedAtUtc = DateTime.UtcNow;
            r.UpdatedBy = user;
        }

        var proof = policy.GenerateCryptographicProof(batchFolio, totalAmount, user);
        _dbContext.SpecializedPayrollAuditLogs.Add(new SpecializedPayrollAuditLog
        {
            CompanyId = companyId,
            EventCategory = "PTU_AUTORIZACION",
            ReferenceFolio = batchFolio,
            TotalAmount = totalAmount,
            AffectedEmployeesCount = records.Count,
            AuthorizedBy = user,
            CryptographicProof = proof,
            Description = $"Dispersión bancaria masiva de reparto de utilidades PTU ejercicio {request.FiscalYear}."
        });

        await _dbContext.SaveChangesAsync();
        return Result<int>.Success(records.Count);
    }
}
