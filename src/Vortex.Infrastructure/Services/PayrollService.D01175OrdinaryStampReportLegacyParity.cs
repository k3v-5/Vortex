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
    public async Task<Result<PayrollOrdinaryStampListResponseLegacyDto>> QueryPayrollOrdinaryStampReportLegacyAsync(
        int companyId,
        int? liquidationId = null,
        string? employeeName = null,
        DateTime? startDateUtc = null,
        DateTime? endDateUtc = null,
        string? folio = null,
        string? serie = null,
        string? stampStatus = null,
        int? depositBatchId = null,
        string? bankReference = null,
        string? payrollNumber = null,
        int? payrollCatalogId = null,
        int? categoryId = null,
        int? periodTypeId = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<PayrollOrdinaryStampListResponseLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var stampProfile = await ResolveStampProfileLegacyAsync(companyId, ct);
        var query = _dbContext.PayrollOrdinaryStampReportRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (liquidationId.HasValue && liquidationId.Value > 0)
            query = query.Where(x => x.LiquidationId == liquidationId.Value);
        if (!string.IsNullOrWhiteSpace(employeeName))
        {
            var emp = employeeName.Trim().ToUpperInvariant();
            query = query.Where(x => x.EmployeeName.ToUpper().Contains(emp));
        }
        if (startDateUtc.HasValue)
            query = query.Where(x => x.PeriodDateUtc >= startDateUtc.Value.Date);
        if (endDateUtc.HasValue)
            query = query.Where(x => x.PeriodDateUtc <= endDateUtc.Value.Date);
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
        if (payrollCatalogId.HasValue && payrollCatalogId.Value > 0)
            query = query.Where(x => x.PayrollCatalogId == payrollCatalogId.Value);
        if (categoryId.HasValue && categoryId.Value > 0)
            query = query.Where(x => x.CategoryId == categoryId.Value);
        if (periodTypeId.HasValue && periodTypeId.Value > 0)
            query = query.Where(x => x.PeriodTypeId == periodTypeId.Value);

        var rows = await query.OrderByDescending(x => x.Id).ToListAsync(ct);
        var items = rows.Select(MapOrdinaryStampRow).ToList();
        return Result<PayrollOrdinaryStampListResponseLegacyDto>.Success(
            new PayrollOrdinaryStampListResponseLegacyDto(stampProfile, items.Count, items));
    }

    public async Task<Result<PayrollOrdinaryStampRowLegacyDto>> SavePayrollOrdinaryStampRecordLegacyAsync(
        SavePayrollOrdinaryStampRecordLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SavePayrollOrdinaryStampRecordLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<PayrollOrdinaryStampRowLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var entity = await _dbContext.PayrollOrdinaryStampReportRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.LiquidationId == request.LiquidationId, ct);

        if (entity == null)
        {
            entity = new PayrollOrdinaryStampReportRecord
            {
                CompanyId = request.CompanyId,
                LiquidationId = request.LiquidationId,
                EmployeeId = request.EmployeeId,
                PeriodId = request.PeriodId,
                PayrollNumber = request.PayrollNumber.Trim().ToUpperInvariant(),
                PayrollCatalogId = request.PayrollCatalogId,
                CategoryId = request.CategoryId,
                PeriodTypeId = request.PeriodTypeId,
                Folio = request.Folio.Trim().ToUpperInvariant(),
                Serie = request.Serie.Trim().ToUpperInvariant(),
                EmployeeName = request.EmployeeName.Trim(),
                EmployeeEmail = request.EmployeeEmail.Trim(),
                StampStatus = "PENDIENTE",
                PeriodDateUtc = request.PeriodDateUtc.Date,
                DepositBatchId = request.DepositBatchId,
                BankReference = request.BankReference.Trim(),
                NetTotalAmount = request.NetTotalAmount,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.PayrollOrdinaryStampReportRecords.Add(entity);
        }
        else
        {
            entity.Folio = request.Folio.Trim().ToUpperInvariant();
            entity.Serie = request.Serie.Trim().ToUpperInvariant();
            entity.EmployeeName = request.EmployeeName.Trim();
            entity.EmployeeEmail = request.EmployeeEmail.Trim();
            entity.PeriodDateUtc = request.PeriodDateUtc.Date;
            entity.NetTotalAmount = request.NetTotalAmount;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<PayrollOrdinaryStampRowLegacyDto>.Success(MapOrdinaryStampRow(entity));
    }

    public async Task<Result<BatchStampOperationResultLegacyDto>> StampOrdinaryPayrollReceiptsLegacyAsync(
        BatchStampPayrollReceiptsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.RecordIds == null || request.RecordIds.Count == 0)
            return Result<BatchStampOperationResultLegacyDto>.Failure("Debe seleccionar al menos un recibo para timbrar.", "EMPTY_STAMP_SELECTION");

        var targets = await _dbContext.PayrollOrdinaryStampReportRecords
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && request.RecordIds.Contains(x.Id))
            .ToListAsync(ct);

        var errors = new List<string>();
        var processed = new List<int>();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        foreach (var rec in targets)
        {
            if (rec.StampStatus != "PENDIENTE")
            {
                errors.Add($"[{rec.LiquidationId}] El recibo ya está en estatus {rec.StampStatus}.");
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
            rec.LastErrorMessage = null;
            rec.UpdatedAtUtc = DateTime.UtcNow;
            rec.UpdatedBy = actor;
            processed.Add(rec.Id);
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<BatchStampOperationResultLegacyDto>.Success(
            new BatchStampOperationResultLegacyDto(processed.Count, errors.Count, errors, processed));
    }

    public async Task<Result<BatchStampOperationResultLegacyDto>> CancelOrdinaryPayrollReceiptsLegacyAsync(
        BatchCancelPayrollReceiptsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.RecordIds == null || request.RecordIds.Count == 0)
            return Result<BatchStampOperationResultLegacyDto>.Failure("Seleccione al menos una liquidación para cancelar", "EMPTY_CANCEL_SELECTION");

        var targets = await _dbContext.PayrollOrdinaryStampReportRecords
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

    public async Task<Result<List<PayrollStampDocumentPacketItemDto>>> GetOrdinaryStampDocumentPacketsLegacyAsync(
        int companyId,
        List<int> recordIds,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordIds == null || recordIds.Count == 0)
            return Result<List<PayrollStampDocumentPacketItemDto>>.Failure("Debe seleccionar al menos un recibo.", "EMPTY_DOCUMENT_SELECTION");

        var rows = await _dbContext.PayrollOrdinaryStampReportRecords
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

    private async Task<PayrollCompanyStampProfileLegacyDto> ResolveStampProfileLegacyAsync(int companyId, CancellationToken ct)
    {
        var comp = await _dbContext.Companies.AsNoTracking().Include(c => c.TaxProfile).FirstOrDefaultAsync(c => c.Id == companyId && !c.IsDeleted, ct);
        return comp == null
            ? new PayrollCompanyStampProfileLegacyDto(companyId, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty)
            : new PayrollCompanyStampProfileLegacyDto(
                companyId, comp.BusinessName, comp.TradeName, comp.Rfc,
                comp.TaxProfile?.PostalCode ?? string.Empty,
                comp.TaxProfile?.TaxRegime ?? string.Empty,
                comp.TaxProfile?.ImssEmployerRegistration ?? string.Empty);
    }

    private static PayrollOrdinaryStampRowLegacyDto MapOrdinaryStampRow(PayrollOrdinaryStampReportRecord e)
    {
        var elapsed = (int)Math.Max(0, (DateTime.UtcNow.Date - e.PeriodDateUtc.Date).TotalDays);
        var (alertLvl, alertHex) = e.StampStatus != "PENDIENTE" ? ("DONE", null)
            : elapsed > 6 ? ("CRITICAL_OVER_6_DAYS", "#B22222")
            : elapsed >= 4 ? ("WARNING_4_DAYS", "#FF4500")
            : ("ON_TIME", null);

        return new(
            e.Id, e.CompanyId, e.LiquidationId, e.EmployeeId, e.PeriodId, e.PayrollNumber, e.PayrollCatalogId,
            e.CategoryId, e.PeriodTypeId, e.Folio, e.Serie, e.EmployeeName, e.EmployeeEmail, e.StampStatus,
            e.PeriodDateUtc, elapsed, alertLvl, alertHex,
            e.StampStatus == "PENDIENTE", e.StampStatus == "TIMBRADA",
            e.StampStatus is "TIMBRADA" or "CANCELADA", e.StampStatus != "CANCELADA",
            e.StampedAtUtc, e.CancelledAtUtc, e.DepositBatchId, e.BankReference,
            e.NetTotalAmount, e.CfdiUuid, e.LastErrorMessage);
    }
}
