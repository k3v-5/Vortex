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
    public async Task<Result<List<SettlementCfdiStampReportLegacyDto>>> ListSettlementCfdiStampReportLegacyAsync(
        int companyId,
        int? id = null,
        string? employeeName = null,
        string? folio = null,
        string? serie = null,
        string? stampStatus = null,
        int? depositBatchId = null,
        string? bankReference = null,
        string? payrollPeriodCode = null,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = ResolveCompanyId(companyId > 0 ? companyId : null);
        var query = _dbContext.SettlementCfdiStampReportRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == resolvedCompanyId);

        if (id is > 0)
            query = query.Where(x => x.Id == id.Value);

        if (!string.IsNullOrWhiteSpace(employeeName))
            query = query.Where(x => x.EmployeeFullName.Contains(employeeName.Trim()) || x.EmployeeCode.Contains(employeeName.Trim()));

        if (!string.IsNullOrWhiteSpace(folio))
            query = query.Where(x => x.SettlementFolio.Contains(folio.Trim()));

        if (!string.IsNullOrWhiteSpace(serie))
            query = query.Where(x => x.Serie.Contains(serie.Trim()));

        if (!string.IsNullOrWhiteSpace(stampStatus) && !string.Equals(stampStatus, "TODOS", StringComparison.OrdinalIgnoreCase))
        {
            var statusNorm = stampStatus.Trim().ToUpperInvariant();
            query = query.Where(x => x.StampStatus == statusNorm);
        }

        if (depositBatchId is > 0)
            query = query.Where(x => x.DepositBatchId == depositBatchId.Value);

        if (!string.IsNullOrWhiteSpace(bankReference))
            query = query.Where(x => x.BankReference != null && x.BankReference.Contains(bankReference.Trim()));

        if (!string.IsNullOrWhiteSpace(payrollPeriodCode))
            query = query.Where(x => x.PayrollPeriodCode.Contains(payrollPeriodCode.Trim()));

        var rows = await query
            .OrderByDescending(x => x.Id)
            .ToListAsync(ct);

        return Result<List<SettlementCfdiStampReportLegacyDto>>.Success(rows.Select(MapSettlementStampDto).ToList());
    }

    public async Task<Result<SettlementCfdiStampReportLegacyDto>> UpsertSettlementCfdiReportItemLegacyAsync(
        UpsertSettlementCfdiReportItemLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertSettlementCfdiReportItemLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<SettlementCfdiStampReportLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        SettlementCfdiStampReportRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.SettlementCfdiStampReportRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<SettlementCfdiStampReportLegacyDto>.Failure($"Finiquito #{request.Id} no encontrado.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new SettlementCfdiStampReportRecord
            {
                CompanyId = request.CompanyId,
                StampStatus = "PENDIENTE",
                CreatedBy = "SYSTEM"
            };
            _dbContext.SettlementCfdiStampReportRecords.Add(entity);
        }

        entity.SettlementFolio = request.SettlementFolio.Trim();
        entity.Serie = request.Serie.Trim().ToUpperInvariant();
        entity.PayrollPeriodCode = request.PayrollPeriodCode.Trim();
        entity.EmployeeCode = request.EmployeeCode.Trim();
        entity.EmployeeFullName = request.EmployeeFullName.Trim();
        entity.EmployeeRfc = request.EmployeeRfc.Trim().ToUpperInvariant();
        entity.DepositBatchId = request.DepositBatchId;
        entity.BankReference = string.IsNullOrWhiteSpace(request.BankReference) ? null : request.BankReference.Trim();
        entity.GrossAmount = decimal.Round(request.GrossAmount, 4);
        entity.TotalDeductions = decimal.Round(request.TotalDeductions, 4);
        entity.NetSettlementAmount = decimal.Round(entity.GrossAmount - entity.TotalDeductions, 4);
        entity.PacName = string.IsNullOrWhiteSpace(request.PacName) ? entity.PacName : request.PacName.Trim();
        entity.UpdatedBy = "SYSTEM";

        await _dbContext.SaveChangesAsync(ct);
        return Result<SettlementCfdiStampReportLegacyDto>.Success(MapSettlementStampDto(entity));
    }

    public async Task<Result<int>> StampSettlementCfdiLegacyAsync(
        StampSettlementCfdiLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new StampSettlementCfdiLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var distinctIds = request.SettlementIds.Distinct().ToList();
        var records = await _dbContext.SettlementCfdiStampReportRecords
            .Where(x => x.CompanyId == request.CompanyId && distinctIds.Contains(x.Id) && !x.IsDeleted)
            .ToListAsync(ct);

        if (records.Count == 0)
            return Result<int>.Failure("Seleccione al menos un finiquito válido para timbrar.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var pac = string.IsNullOrWhiteSpace(request.PacName) ? "PAC-CFDI40" : request.PacName.Trim();
        var now = DateTime.UtcNow;

        foreach (var r in records)
        {
            if (r.StampStatus == "CANCELADA")
                return Result<int>.Failure($"El finiquito {r.SettlementFolio} se encuentra CANCELADO y no puede timbrarse.", "INVALID_STATE");

            r.StampStatus = "TIMBRADA";
            r.FiscalUuid ??= Guid.NewGuid().ToString("D").ToUpperInvariant();
            r.PacName = pac;
            r.StampedAtUtc = now;
            r.PdfDocumentName = $"Recibo_{r.Id}";
            r.LastStampError = null;
            r.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(records.Count);
    }

    public async Task<Result<int>> CancelSettlementCfdiLegacyAsync(
        CancelSettlementCfdiLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new CancelSettlementCfdiLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<int>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var distinctIds = request.SettlementIds.Distinct().ToList();
        var records = await _dbContext.SettlementCfdiStampReportRecords
            .Where(x => x.CompanyId == request.CompanyId && distinctIds.Contains(x.Id) && !x.IsDeleted)
            .ToListAsync(ct);

        if (records.Count == 0)
            return Result<int>.Failure("Seleccione al menos un finiquito para cancelar.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var now = DateTime.UtcNow;

        foreach (var r in records)
        {
            if (string.IsNullOrWhiteSpace(r.FiscalUuid) || r.StampStatus != "TIMBRADA")
                return Result<int>.Failure($"Folio Fiscal no encontrado para cancelar en finiquito #{r.Id}.", "NO_UUID");

            r.StampStatus = "CANCELADA";
            r.CancelSentAtUtc = now;
            r.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<int>.Success(records.Count);
    }

    public async Task<Result<SettlementCfdiStampReportLegacyDto>> RecordSettlementStampErrorLegacyAsync(
        RecordSettlementStampErrorLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.SettlementId <= 0 || string.IsNullOrWhiteSpace(request.ErrorMessage))
            return Result<SettlementCfdiStampReportLegacyDto>.Failure("CompanyId, SettlementId y ErrorMessage son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.SettlementCfdiStampReportRecords
            .FirstOrDefaultAsync(x => x.Id == request.SettlementId && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<SettlementCfdiStampReportLegacyDto>.Failure($"Finiquito #{request.SettlementId} no encontrado.", "NOT_FOUND");

        entity.StampStatus = "ERROR";
        entity.LastStampError = request.ErrorMessage.Trim();
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<SettlementCfdiStampReportLegacyDto>.Success(MapSettlementStampDto(entity));
    }

    public async Task<Result<SettlementCfdiDocumentPacketLegacyDto>> GetSettlementCfdiDocumentPacketLegacyAsync(
        int companyId,
        int settlementId,
        CancellationToken ct = default)
    {
        var resolvedCompanyId = ResolveCompanyId(companyId > 0 ? companyId : null);
        var entity = await _dbContext.SettlementCfdiStampReportRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == settlementId && x.CompanyId == resolvedCompanyId && !x.IsDeleted, ct);
        if (entity == null)
            return Result<SettlementCfdiDocumentPacketLegacyDto>.Failure($"Finiquito #{settlementId} no encontrado.", "NOT_FOUND");

        var baseName = string.IsNullOrWhiteSpace(entity.PdfDocumentName) ? $"Recibo_{entity.Id}" : entity.PdfDocumentName;
        var hasPdf = !string.IsNullOrWhiteSpace(entity.PdfDocumentName);
        var hasXml = !string.IsNullOrWhiteSpace(entity.FiscalUuid);

        return Result<SettlementCfdiDocumentPacketLegacyDto>.Success(new SettlementCfdiDocumentPacketLegacyDto(
            entity.Id,
            entity.SettlementFolio,
            hasPdf,
            hasXml,
            $"{baseName}.pdf",
            $"{baseName}.xml",
            entity.FiscalUuid));
    }

    private static SettlementCfdiStampReportLegacyDto MapSettlementStampDto(SettlementCfdiStampReportRecord r) => new(
        r.Id,
        r.CompanyId,
        r.SettlementFolio,
        r.Serie,
        r.PayrollPeriodCode,
        r.EmployeeCode,
        r.EmployeeFullName,
        r.EmployeeRfc,
        r.DepositBatchId,
        r.BankReference,
        r.GrossAmount,
        r.TotalDeductions,
        r.NetSettlementAmount,
        r.StampStatus,
        r.FiscalUuid,
        r.PacName,
        r.StampedAtUtc,
        r.CancelSentAtUtc,
        r.PdfDocumentName,
        r.LastStampError);
}
