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
    public async Task<Result<IReadOnlyList<EmployeeCourtOrderedAlimonyDto>>> GetCourtOrderedAlimoniesAsync(int companyId)
    {

        var list = await _dbContext.EmployeeCourtOrderedAlimonyRecords
            .OrderBy(a => a.EmployeeNumber)
            .Select(a => new EmployeeCourtOrderedAlimonyDto(
                a.Id,
                a.CompanyId,
                a.EmployeeId,
                a.EmployeeNumber,
                a.EmployeeFullName,
                a.CourtOrderNumber,
                a.FamilyCourtName,
                a.BeneficiaryName,
                a.DiscountType,
                a.DiscountPercentage,
                a.FixedDiscountAmount,
                a.ApplyToOrdinaries,
                a.ApplyToBonusAndPtu,
                a.PayInCash,
                a.BeneficiaryBankName,
                a.BeneficiaryAccountNumber,
                a.BeneficiaryClabe,
                a.Status,
                a.Observations,
                a.CreatedAtUtc
            ))
            .ToListAsync();

        return Result<IReadOnlyList<EmployeeCourtOrderedAlimonyDto>>.Success(list);
    }

    public async Task<Result<EmployeeCourtOrderedAlimonyDto>> CreateCourtOrderedAlimonyAsync(int companyId, RegisterCourtOrderedAlimonyRequest request, string user)
    {

        var policy = GetPolicy(companyId);
        if (policy.RequiresCryptographicAuthorizationForDisbursement() && string.IsNullOrWhiteSpace(request.ApprovalToken))
            return Result<EmployeeCourtOrderedAlimonyDto>.Failure("La política corporativa estricta exige token de autorización para registrar o modificar pensiones alimenticias judiciales.");

        var entity = new EmployeeCourtOrderedAlimonyRecord
        {
            CompanyId = companyId,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = $"EMP-{request.EmployeeId:D3}",
            EmployeeFullName = $"Trabajador #{request.EmployeeId}",
            CourtOrderNumber = request.CourtOrderNumber,
            FamilyCourtName = request.FamilyCourtName,
            BeneficiaryName = request.BeneficiaryName,
            DiscountType = request.DiscountType,
            DiscountPercentage = request.DiscountPercentage,
            FixedDiscountAmount = request.FixedDiscountAmount,
            ApplyToOrdinaries = request.ApplyToOrdinaries,
            ApplyToBonusAndPtu = request.ApplyToBonusAndPtu,
            PayInCash = request.PayInCash,
            BeneficiaryBankName = request.BeneficiaryBankName,
            BeneficiaryAccountNumber = request.BeneficiaryAccountNumber,
            BeneficiaryClabe = request.BeneficiaryClabe,
            Status = "ACTIVO",
            Observations = request.Observations ?? "Orden judicial de pensión alimenticia registrada.",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _dbContext.EmployeeCourtOrderedAlimonyRecords.Add(entity);

        var proof = policy.GenerateCryptographicProof(request.CourtOrderNumber, request.FixedDiscountAmount > 0 ? request.FixedDiscountAmount : request.DiscountPercentage, user);
        _dbContext.SpecializedPayrollAuditLogs.Add(new SpecializedPayrollAuditLog
        {
            CompanyId = companyId,
            EventCategory = "PENSION_ALIMENTICIA_MODIFICACION",
            ReferenceFolio = request.CourtOrderNumber,
            TotalAmount = request.FixedDiscountAmount,
            AffectedEmployeesCount = 1,
            AuthorizedBy = user,
            CryptographicProof = proof,
            Description = $"Registro de orden judicial de pensión alimenticia a favor de {request.BeneficiaryName}."
        });

        await _dbContext.SaveChangesAsync();

        var dto = new EmployeeCourtOrderedAlimonyDto(
            entity.Id,
            entity.CompanyId,
            entity.EmployeeId,
            entity.EmployeeNumber,
            entity.EmployeeFullName,
            entity.CourtOrderNumber,
            entity.FamilyCourtName,
            entity.BeneficiaryName,
            entity.DiscountType,
            entity.DiscountPercentage,
            entity.FixedDiscountAmount,
            entity.ApplyToOrdinaries,
            entity.ApplyToBonusAndPtu,
            entity.PayInCash,
            entity.BeneficiaryBankName,
            entity.BeneficiaryAccountNumber,
            entity.BeneficiaryClabe,
            entity.Status,
            entity.Observations,
            entity.CreatedAtUtc
        );

        return Result<EmployeeCourtOrderedAlimonyDto>.Success(dto);
    }

    public async Task<Result<EmployeeCourtOrderedAlimonyDto>> UpdateCourtOrderedAlimonyStatusAsync(int companyId, UpdateCourtOrderedAlimonyStatusRequest request, string user)
    {

        var entity = await _dbContext.EmployeeCourtOrderedAlimonyRecords.FindAsync(request.AlimonyId);
        if (entity == null || entity.CompanyId != companyId)
            return Result<EmployeeCourtOrderedAlimonyDto>.Failure("Registro de pensión alimenticia no encontrado.");

        var policy = GetPolicy(companyId);
        if (policy.RequiresCryptographicAuthorizationForDisbursement() && string.IsNullOrWhiteSpace(request.ApprovalToken))
            return Result<EmployeeCourtOrderedAlimonyDto>.Failure("La política corporativa estricta exige token de autorización para suspender o cancelar pensiones alimenticias.");

        entity.Status = request.Status;
        entity.Observations += $" | Cambio Estatus a {request.Status}: {request.Reason}";
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = user;

        await _dbContext.SaveChangesAsync();

        var dto = new EmployeeCourtOrderedAlimonyDto(
            entity.Id,
            entity.CompanyId,
            entity.EmployeeId,
            entity.EmployeeNumber,
            entity.EmployeeFullName,
            entity.CourtOrderNumber,
            entity.FamilyCourtName,
            entity.BeneficiaryName,
            entity.DiscountType,
            entity.DiscountPercentage,
            entity.FixedDiscountAmount,
            entity.ApplyToOrdinaries,
            entity.ApplyToBonusAndPtu,
            entity.PayInCash,
            entity.BeneficiaryBankName,
            entity.BeneficiaryAccountNumber,
            entity.BeneficiaryClabe,
            entity.Status,
            entity.Observations,
            entity.CreatedAtUtc
        );

        return Result<EmployeeCourtOrderedAlimonyDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<EmployeeFonacotCreditDto>>> GetFonacotCreditsAsync(int companyId)
    {

        var list = await _dbContext.EmployeeFonacotCreditRecords
            .OrderBy(f => f.EmployeeNumber)
            .Select(f => new EmployeeFonacotCreditDto(
                f.Id,
                f.CompanyId,
                f.EmployeeId,
                f.EmployeeNumber,
                f.EmployeeFullName,
                f.CreditNumber,
                f.MonthlyRetentionAmount,
                f.PeriodRetentionAmount,
                f.TotalCreditAmount,
                f.OutstandingBalance,
                f.TotalTermsMonths,
                f.MonthsPaid,
                f.Status,
                f.Remarks,
                f.CreatedAtUtc
            ))
            .ToListAsync();

        return Result<IReadOnlyList<EmployeeFonacotCreditDto>>.Success(list);
    }

    public async Task<Result<EmployeeFonacotCreditDto>> CreateFonacotCreditAsync(int companyId, RegisterFonacotCreditRequest request, string user)
    {

        var entity = new EmployeeFonacotCreditRecord
        {
            CompanyId = companyId,
            EmployeeId = request.EmployeeId,
            EmployeeNumber = $"EMP-{request.EmployeeId:D3}",
            EmployeeFullName = $"Trabajador #{request.EmployeeId}",
            CreditNumber = request.CreditNumber,
            MonthlyRetentionAmount = request.MonthlyRetentionAmount,
            PeriodRetentionAmount = Math.Round(request.MonthlyRetentionAmount / 4.0m, 2),
            TotalCreditAmount = request.TotalCreditAmount,
            OutstandingBalance = request.TotalCreditAmount,
            TotalTermsMonths = request.TotalTermsMonths,
            MonthsPaid = 0,
            Status = "VIGENTE",
            Remarks = request.Remarks ?? "Crédito FONACOT registrado.",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _dbContext.EmployeeFonacotCreditRecords.Add(entity);
        await _dbContext.SaveChangesAsync();

        var dto = new EmployeeFonacotCreditDto(
            entity.Id,
            entity.CompanyId,
            entity.EmployeeId,
            entity.EmployeeNumber,
            entity.EmployeeFullName,
            entity.CreditNumber,
            entity.MonthlyRetentionAmount,
            entity.PeriodRetentionAmount,
            entity.TotalCreditAmount,
            entity.OutstandingBalance,
            entity.TotalTermsMonths,
            entity.MonthsPaid,
            entity.Status,
            entity.Remarks,
            entity.CreatedAtUtc
        );

        return Result<EmployeeFonacotCreditDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyList<FonacotLayoutBatchImportDto>>> GetFonacotLayoutImportsAsync(int companyId)
    {

        var list = await _dbContext.FonacotLayoutBatchImportRecords
            .OrderByDescending(f => f.Year).ThenByDescending(f => f.Month)
            .Select(f => new FonacotLayoutBatchImportDto(
                f.Id,
                f.CompanyId,
                f.BatchFolio,
                f.Year,
                f.Month,
                f.TotalCreditsCount,
                f.TotalBilledByFonacot,
                f.TotalWithheldByPayroll,
                f.DiscrepancyAmount,
                f.DiscrepancyStatus,
                f.FileName,
                f.Status,
                f.CreatedAtUtc
            ))
            .ToListAsync();

        return Result<IReadOnlyList<FonacotLayoutBatchImportDto>>.Success(list);
    }

    public async Task<Result<FonacotLayoutBatchImportDto>> ImportFonacotLayoutBatchAsync(int companyId, ImportFonacotLayoutBatchRequest request, string user)
    {

        var currentWithheld = await _dbContext.EmployeeFonacotCreditRecords
            .Where(f => f.Status == "VIGENTE")
            .SumAsync(f => f.MonthlyRetentionAmount);

        var discrepancy = Math.Abs(request.TotalBilledByFonacot - currentWithheld);
        var status = discrepancy == 0.00m ? "CUADRADO" : "CON_DIFERENCIAS";
        var batchFolio = $"FON-{request.Year}-{request.Month:D2}-{DateTime.UtcNow:mmss}";

        var batch = new FonacotLayoutBatchImportRecord
        {
            CompanyId = companyId,
            BatchFolio = batchFolio,
            Year = request.Year,
            Month = request.Month,
            TotalCreditsCount = request.TotalCreditsCount,
            TotalBilledByFonacot = request.TotalBilledByFonacot,
            TotalWithheldByPayroll = currentWithheld,
            DiscrepancyAmount = discrepancy,
            DiscrepancyStatus = status,
            FileName = request.FileName,
            Status = "PROCESADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = user
        };

        _dbContext.FonacotLayoutBatchImportRecords.Add(batch);
        await _dbContext.SaveChangesAsync();

        var dto = new FonacotLayoutBatchImportDto(
            batch.Id,
            batch.CompanyId,
            batch.BatchFolio,
            batch.Year,
            batch.Month,
            batch.TotalCreditsCount,
            batch.TotalBilledByFonacot,
            batch.TotalWithheldByPayroll,
            batch.DiscrepancyAmount,
            batch.DiscrepancyStatus,
            batch.FileName,
            batch.Status,
            batch.CreatedAtUtc
        );

        return Result<FonacotLayoutBatchImportDto>.Success(dto);
    }
}
