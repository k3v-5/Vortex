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
    public async Task<Result<IReadOnlyList<YearEndBonusCalculationDto>>> GetYearEndBonusRecordsAsync(int companyId, int fiscalYear)
    {

        var list = await _dbContext.YearEndBonusCalculationRecords
            .Where(b => b.FiscalYear == fiscalYear)
            .OrderBy(b => b.EmployeeNumber)
            .Select(b => new YearEndBonusCalculationDto(
                b.Id,
                b.CompanyId,
                b.FiscalYear,
                b.EmployeeId,
                b.EmployeeNumber,
                b.EmployeeFullName,
                b.Department,
                b.JobPosition,
                b.HireDate,
                b.DailySalary,
                b.IntegratedSalarySbc,
                b.DaysWorkedInYear,
                b.StatutoryBonusDays,
                b.ProportionalBonusDays,
                b.GrossBonusAmountFiscal,
                b.ExemptAmountUmas,
                b.TaxableAmount,
                b.WithheldIsrAmount,
                b.NetFiscalBonusPayable,
                b.NonFiscalBonusAmount,
                b.TotalNetBonusPayable,
                b.PaymentStatus,
                b.DisbursementDateUtc,
                b.BankAccountOrClabe,
                b.BankName,
                b.TreasuryDisbursementFolio,
                b.FiscalUuid,
                b.StampedAtUtc,
                b.Notes,
                b.CreatedAtUtc
            ))
            .ToListAsync();

        return Result<IReadOnlyList<YearEndBonusCalculationDto>>.Success(list);
    }

    public async Task<Result<IReadOnlyList<YearEndBonusCalculationDto>>> CalculateYearEndBonusBatchAsync(int companyId, CalculateYearEndBonusRequest request, string user)
    {

        var policy = GetPolicy(companyId);
        var statutoryDays = request.OverrideStatutoryBonusDays ?? policy.GetStatutoryBonusDays();
        var umaValue = await StatutoryReferenceResolver.ResolveUmaDailyAsync(_dbContext, companyId, request.FiscalYear);
        var exemptLimit = policy.GetBonusExemptUmas() * umaValue;

        var existing = await _dbContext.YearEndBonusCalculationRecords
            .Where(b => b.FiscalYear == request.FiscalYear)
            .ToListAsync();

        if (existing.Any())
        {
            foreach (var rec in existing)
            {
                rec.StatutoryBonusDays = statutoryDays;
                rec.ProportionalBonusDays = Math.Round((decimal)rec.DaysWorkedInYear / 365.0m * statutoryDays, 2);
                rec.GrossBonusAmountFiscal = Math.Round(rec.ProportionalBonusDays * rec.DailySalary, 2);
                rec.ExemptAmountUmas = Math.Min(rec.GrossBonusAmountFiscal, exemptLimit);
                rec.TaxableAmount = Math.Max(0.00m, rec.GrossBonusAmountFiscal - rec.ExemptAmountUmas);
                rec.WithheldIsrAmount = Math.Round(rec.TaxableAmount * 0.185m, 2);
                rec.NetFiscalBonusPayable = rec.GrossBonusAmountFiscal - rec.WithheldIsrAmount;
                rec.TotalNetBonusPayable = rec.NetFiscalBonusPayable + rec.NonFiscalBonusAmount;
                rec.UpdatedAtUtc = DateTime.UtcNow;
                rec.UpdatedBy = user;
            }
        }
        else
        {
            var newRec = new YearEndBonusCalculationRecord
            {
                CompanyId = companyId,
                FiscalYear = request.FiscalYear,
                EmployeeId = 101,
                EmployeeNumber = "OP-101",
                EmployeeFullName = "Héctor Manuel Cavazos Flores",
                Department = "OPERACIONES",
                JobPosition = "Operador Tractocamión Foráneo",
                HireDate = DateTime.UtcNow.AddYears(-2),
                DailySalary = 850.00m,
                IntegratedSalarySbc = 850.00m * 1.0452m,
                DaysWorkedInYear = 365,
                StatutoryBonusDays = statutoryDays,
                ProportionalBonusDays = statutoryDays,
                GrossBonusAmountFiscal = Math.Round(statutoryDays * 850.00m, 2),
                ExemptAmountUmas = Math.Min(statutoryDays * 850.00m, exemptLimit),
                TaxableAmount = Math.Max(0.00m, (statutoryDays * 850.00m) - Math.Min(statutoryDays * 850.00m, exemptLimit)),
                WithheldIsrAmount = Math.Round(Math.Max(0.00m, (statutoryDays * 850.00m) - Math.Min(statutoryDays * 850.00m, exemptLimit)) * 0.185m, 2),
                NetFiscalBonusPayable = Math.Round(statutoryDays * 850.00m, 2) - Math.Round(Math.Max(0.00m, (statutoryDays * 850.00m) - Math.Min(statutoryDays * 850.00m, exemptLimit)) * 0.185m, 2),
                NonFiscalBonusAmount = 4500.00m,
                TotalNetBonusPayable = (Math.Round(statutoryDays * 850.00m, 2) - Math.Round(Math.Max(0.00m, (statutoryDays * 850.00m) - Math.Min(statutoryDays * 850.00m, exemptLimit)) * 0.185m, 2)) + 4500.00m,
                PaymentStatus = "CALCULADO",
                Notes = request.Notes ?? "Cálculo masivo de aguinaldo generado."
            };
            _dbContext.YearEndBonusCalculationRecords.Add(newRec);
        }

        await _dbContext.SaveChangesAsync();
        return await GetYearEndBonusRecordsAsync(companyId, request.FiscalYear);
    }

    public async Task<Result<YearEndBonusCalculationDto>> AdjustYearEndBonusRecordAsync(int companyId, AdjustYearEndBonusRecordRequest request, string user)
    {

        var rec = await _dbContext.YearEndBonusCalculationRecords.FindAsync(request.RecordId);
        if (rec == null || rec.CompanyId != companyId)
            return Result<YearEndBonusCalculationDto>.Failure("Registro de aguinaldo no encontrado.");

        var policy = GetPolicy(companyId);
        var umaValue = await StatutoryReferenceResolver.ResolveUmaDailyAsync(_dbContext, companyId, rec.FiscalYear);
        var exemptLimit = policy.GetBonusExemptUmas() * umaValue;

        rec.DaysWorkedInYear = request.DaysWorkedInYear;
        rec.DailySalary = request.DailySalary;
        rec.NonFiscalBonusAmount = request.NonFiscalBonusAmount;
        rec.ProportionalBonusDays = Math.Round((decimal)request.DaysWorkedInYear / 365.0m * rec.StatutoryBonusDays, 2);
        rec.GrossBonusAmountFiscal = Math.Round(rec.ProportionalBonusDays * request.DailySalary, 2);
        rec.ExemptAmountUmas = Math.Min(rec.GrossBonusAmountFiscal, exemptLimit);
        rec.TaxableAmount = Math.Max(0.00m, rec.GrossBonusAmountFiscal - rec.ExemptAmountUmas);
        rec.WithheldIsrAmount = Math.Round(rec.TaxableAmount * 0.185m, 2);
        rec.NetFiscalBonusPayable = rec.GrossBonusAmountFiscal - rec.WithheldIsrAmount;
        rec.TotalNetBonusPayable = rec.NetFiscalBonusPayable + request.NonFiscalBonusAmount;
        rec.Notes += $" | Ajuste: {request.Reason}";
        rec.UpdatedAtUtc = DateTime.UtcNow;
        rec.UpdatedBy = user;

        await _dbContext.SaveChangesAsync();

        var dto = new YearEndBonusCalculationDto(
            rec.Id,
            rec.CompanyId,
            rec.FiscalYear,
            rec.EmployeeId,
            rec.EmployeeNumber,
            rec.EmployeeFullName,
            rec.Department,
            rec.JobPosition,
            rec.HireDate,
            rec.DailySalary,
            rec.IntegratedSalarySbc,
            rec.DaysWorkedInYear,
            rec.StatutoryBonusDays,
            rec.ProportionalBonusDays,
            rec.GrossBonusAmountFiscal,
            rec.ExemptAmountUmas,
            rec.TaxableAmount,
            rec.WithheldIsrAmount,
            rec.NetFiscalBonusPayable,
            rec.NonFiscalBonusAmount,
            rec.TotalNetBonusPayable,
            rec.PaymentStatus,
            rec.DisbursementDateUtc,
            rec.BankAccountOrClabe,
            rec.BankName,
            rec.TreasuryDisbursementFolio,
            rec.FiscalUuid,
            rec.StampedAtUtc,
            rec.Notes,
            rec.CreatedAtUtc
        );

        return Result<YearEndBonusCalculationDto>.Success(dto);
    }

    public async Task<Result<int>> DisburseYearEndBonusBatchAsync(int companyId, DisburseYearEndBonusBatchRequest request, string user)
    {

        var policy = GetPolicy(companyId);
        if (policy.RequiresCryptographicAuthorizationForDisbursement() && string.IsNullOrWhiteSpace(request.ApprovalToken))
            return Result<int>.Failure("La política corporativa estricta exige token de autorización para la dispersión de fondos.");

        var records = await _dbContext.YearEndBonusCalculationRecords
            .Where(b => b.FiscalYear == request.FiscalYear && (request.RecordIds == null || !request.RecordIds.Any() || request.RecordIds.Contains(b.Id)))
            .ToListAsync();

        var batchFolio = $"DISP-AGU-{request.FiscalYear}-{DateTime.UtcNow:yyyyMMddHHmmss}";
        var totalAmount = records.Sum(r => r.TotalNetBonusPayable);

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
            EventCategory = "AGUINALDO_DISPERSION",
            ReferenceFolio = batchFolio,
            TotalAmount = totalAmount,
            AffectedEmployeesCount = records.Count,
            AuthorizedBy = user,
            CryptographicProof = proof,
            Description = $"Dispersión bancaria masiva de aguinaldo ejercicio {request.FiscalYear} vía {request.PaymentMethod}."
        });

        await _dbContext.SaveChangesAsync();
        return Result<int>.Success(records.Count);
    }
}
