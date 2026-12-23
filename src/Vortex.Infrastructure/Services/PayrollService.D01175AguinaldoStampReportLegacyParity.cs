using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    public async Task<Result<List<PayrollAguinaldoStampRowLegacyDto>>> QueryPayrollAguinaldoStampReportLegacyAsync(
        int companyId,
        int? liquidationId = null,
        string? employeeName = null,
        string? folio = null,
        string? serie = null,
        string? stampStatus = null,
        int? depositBatchId = null,
        string? bankReference = null,
        string? payrollNumber = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<PayrollAguinaldoStampRowLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.PayrollAguinaldoStampReportRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (liquidationId.HasValue && liquidationId.Value > 0)
            query = query.Where(x => x.LiquidationId == liquidationId.Value);
        if (!string.IsNullOrWhiteSpace(employeeName))
        {
            var emp = employeeName.Trim().ToUpperInvariant();
            query = query.Where(x => x.EmployeeName.ToUpper().Contains(emp));
        }
        if (!string.IsNullOrWhiteSpace(folio))
        {
            var f = folio.Trim().ToUpperInvariant();
            query = query.Where(x => x.Folio.ToUpper().Contains(f));
        }
        if (!string.IsNullOrWhiteSpace(serie))
        {
            var s = serie.Trim().ToUpperInvariant();
            query = query.Where(x => x.Serie.ToUpper().Contains(s));
        }
        if (!string.IsNullOrWhiteSpace(stampStatus) && !string.Equals(stampStatus, "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var st = stampStatus.Trim().ToUpperInvariant();
            query = query.Where(x => x.StampStatus == st);
        }
        if (depositBatchId.HasValue && depositBatchId.Value > 0)
            query = query.Where(x => x.DepositBatchId == depositBatchId.Value);
        if (!string.IsNullOrWhiteSpace(bankReference))
        {
            var br = bankReference.Trim().ToUpperInvariant();
            query = query.Where(x => x.BankReference.ToUpper().Contains(br));
        }
        if (!string.IsNullOrWhiteSpace(payrollNumber))
        {
            var p = payrollNumber.Trim().ToUpperInvariant();
            query = query.Where(x => x.PayrollNumber.ToUpper().Contains(p));
        }

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        return Result<List<PayrollAguinaldoStampRowLegacyDto>>.Success(rows.Select(MapAguinaldoStampRow).ToList());
    }

    public async Task<Result<PayrollAguinaldoStampRowLegacyDto>> SavePayrollAguinaldoStampRecordLegacyAsync(
        SavePayrollAguinaldoStampRecordLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePayrollAguinaldoStampRecordLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PayrollAguinaldoStampRowLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = await _dbContext.PayrollAguinaldoStampReportRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.LiquidationId == request.LiquidationId, ct);

        if (entity == null)
        {
            entity = new PayrollAguinaldoStampReportRecord
            {
                CompanyId = request.CompanyId,
                LiquidationId = request.LiquidationId,
                EmployeeId = request.EmployeeId,
                PeriodId = request.PeriodId,
                PayrollNumber = request.PayrollNumber.Trim().ToUpperInvariant(),
                Folio = request.Folio.Trim().ToUpperInvariant(),
                Serie = request.Serie.Trim().ToUpperInvariant(),
                EmployeeName = request.EmployeeName.Trim(),
                StampStatus = "PENDIENTE",
                PeriodDateUtc = request.PeriodDateUtc.Date,
                DepositBatchId = request.DepositBatchId,
                BankReference = request.BankReference.Trim(),
                AguinaldoAmount = request.AguinaldoAmount,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.PayrollAguinaldoStampReportRecords.Add(entity);
        }
        else
        {
            entity.EmployeeName = request.EmployeeName.Trim();
            entity.AguinaldoAmount = request.AguinaldoAmount;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<PayrollAguinaldoStampRowLegacyDto>.Success(MapAguinaldoStampRow(entity));
    }

    public async Task<Result<BatchStampOperationResultLegacyDto>> StampAguinaldoPayrollReceiptsLegacyAsync(
        BatchStampPayrollReceiptsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.RecordIds == null || request.RecordIds.Count == 0)
            return Result<BatchStampOperationResultLegacyDto>.Failure("Debe seleccionar al menos un recibo.", "EMPTY_STAMP_SELECTION");

        var targets = await _dbContext.PayrollAguinaldoStampReportRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && request.RecordIds.Contains(x.Id))
            .ToListAsync(ct);

        var errors = new List<string>();
        var processed = new List<int>();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        foreach (var rec in targets)
        {
            if (rec.StampStatus != "PENDIENTE")
            {
                errors.Add($"[{rec.LiquidationId}] Ya procesado.");
                continue;
            }
            if (!string.IsNullOrWhiteSpace(request.SimulatedErrorMessage))
            {
                rec.LastErrorMessage = request.SimulatedErrorMessage.Trim();
                rec.UpdatedAtUtc = DateTime.UtcNow;
                rec.UpdatedBy = actor;
                errors.Add($"[{rec.LiquidationId}]{rec.LastErrorMessage}");
                continue;
            }

            rec.CfdiUuid = Guid.NewGuid().ToString().ToUpperInvariant();
            rec.StampStatus = "TIMBRADA";
            rec.StampedAtUtc = DateTime.UtcNow;
            rec.AccountingPolicyId = rec.LiquidationId + 90000;
            rec.LastErrorMessage = null;
            rec.UpdatedAtUtc = DateTime.UtcNow;
            rec.UpdatedBy = actor;
            processed.Add(rec.Id);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<BatchStampOperationResultLegacyDto>.Success(
            new BatchStampOperationResultLegacyDto(processed.Count, errors.Count, errors, processed));
    }

    public async Task<Result<BatchStampOperationResultLegacyDto>> CancelAguinaldoPayrollReceiptsLegacyAsync(
        BatchCancelPayrollReceiptsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.RecordIds == null || request.RecordIds.Count == 0)
            return Result<BatchStampOperationResultLegacyDto>.Failure("Seleccione al menos una liquidación para cancelar", "EMPTY_CANCEL_SELECTION");

        var targets = await _dbContext.PayrollAguinaldoStampReportRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && request.RecordIds.Contains(x.Id))
            .ToListAsync(ct);

        var errors = new List<string>();
        var processed = new List<int>();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        foreach (var rec in targets)
        {
            if (string.IsNullOrWhiteSpace(rec.CfdiUuid))
            {
                errors.Add("Error al consultar el uuid del recibo");
                continue;
            }
            rec.StampStatus = "CANCELADA";
            rec.CancelledAtUtc = DateTime.UtcNow;
            rec.UpdatedAtUtc = DateTime.UtcNow;
            rec.UpdatedBy = actor;
            processed.Add(rec.Id);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<BatchStampOperationResultLegacyDto>.Success(
            new BatchStampOperationResultLegacyDto(processed.Count, errors.Count, errors, processed));
    }

    public async Task<Result<List<PayrollStampDocumentPacketItemDto>>> GetAguinaldoStampDocumentPacketsLegacyAsync(
        int companyId,
        List<int> recordIds,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordIds == null || recordIds.Count == 0)
            return Result<List<PayrollStampDocumentPacketItemDto>>.Failure("Debe seleccionar al menos un recibo.", "EMPTY_DOCUMENT_SELECTION");

        var rows = await _dbContext.PayrollAguinaldoStampReportRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && recordIds.Contains(x.Id))
            .ToListAsync(ct);

        var list = rows.Select(r => new PayrollStampDocumentPacketItemDto(
            r.Id, r.LiquidationId,
            r.StampStatus is "TIMBRADA" or "CANCELADA",
            !string.IsNullOrWhiteSpace(r.CfdiUuid),
            $"Recibo_{r.LiquidationId}.pdf",
            $"Recibo_{r.LiquidationId}.xml")).ToList();

        return Result<List<PayrollStampDocumentPacketItemDto>>.Success(list);
    }

    private static PayrollAguinaldoStampRowLegacyDto MapAguinaldoStampRow(PayrollAguinaldoStampReportRecord e) =>
        new(
            e.Id, e.CompanyId, e.LiquidationId, e.EmployeeId, e.PeriodId, e.PayrollNumber, e.Folio, e.Serie,
            e.EmployeeName, e.StampStatus, e.PeriodDateUtc,
            e.StampStatus == "TIMBRADA", e.StampStatus is "TIMBRADA" or "CANCELADA",
            e.StampedAtUtc, e.CancelledAtUtc, e.DepositBatchId, e.BankReference,
            e.AguinaldoAmount, e.CfdiUuid, e.LastErrorMessage, e.AccountingPolicyId);
}
