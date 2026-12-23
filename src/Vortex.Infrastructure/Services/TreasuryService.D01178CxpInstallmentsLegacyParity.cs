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

public partial class TreasuryService
{
    public async Task<Result<List<CxpInvoiceInstallmentLegacyDto>>> QueryCxpInstallmentsLegacyAsync(
        int companyId,
        int cxpInvoiceId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || cxpInvoiceId <= 0)
            return Result<List<CxpInvoiceInstallmentLegacyDto>>.Failure("CompanyId y CxpInvoiceId son obligatorios.", "VALIDATION_ERROR");

        var rows = await _context.CxpInvoiceInstallmentLegacyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.CxpInvoiceId == cxpInvoiceId)
            .OrderBy(r => r.InstallmentNumber)
            .ThenBy(r => r.Id)
            .ToListAsync(ct);

        return Result<List<CxpInvoiceInstallmentLegacyDto>>.Success(
            rows.Select(MapCxpInstallmentToDto).ToList());
    }

    public async Task<Result<CxpInvoiceInstallmentLegacyDto>> GetCxpInstallmentDetailLegacyAsync(
        int companyId,
        int installmentId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || installmentId <= 0)
            return Result<CxpInvoiceInstallmentLegacyDto>.Failure("CompanyId y InstallmentId son obligatorios.", "VALIDATION_ERROR");

        var row = await _context.CxpInvoiceInstallmentLegacyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == installmentId, ct);

        return row is null
            ? Result<CxpInvoiceInstallmentLegacyDto>.Failure("Parcialidad CxP no encontrada.", "NOT_FOUND")
            : Result<CxpInvoiceInstallmentLegacyDto>.Success(MapCxpInstallmentToDto(row));
    }

    public async Task<Result<List<CxpInvoiceInstallmentLegacyDto>>> SaveCxpInstallmentLegacyAsync(
        SaveCxpInvoiceInstallmentLegacyRequest request,
        CancellationToken ct = default)
    {
        var validation = await new SaveCxpInvoiceInstallmentLegacyRequestValidator().ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<List<CxpInvoiceInstallmentLegacyDto>>.Failure(validation.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        if (request.IsAutomaticInstallments && request.NumberOfInstallments <= 0)
            return Result<List<CxpInvoiceInstallmentLegacyDto>>.Failure(
                "Debes ingresar un numero valido de parcialidades para generarlas en automatico.",
                "INVALID_INSTALLMENT_COUNT");

        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var policyDate = request.PolicyDateUtc.Date;
        var now = DateTime.UtcNow;

        if (request.Id.HasValue && request.Id.Value > 0)
        {
            var erpClosed = await _context.ErpAccountingPeriods
                .AsNoTracking()
                .AnyAsync(p => p.CompanyId == request.CompanyId
                    && p.FiscalYear == policyDate.Year
                    && p.PeriodMonth == policyDate.Month
                    && p.IsClosed, ct);

            var fiscalClosed = await _context.AccountingFiscalPeriods
                .AsNoTracking()
                .AnyAsync(p => p.CompanyId == request.CompanyId
                    && p.FiscalYear == policyDate.Year
                    && p.FiscalMonth == policyDate.Month
                    && p.PeriodStatus != "ABIERTO", ct);

            if (erpClosed || fiscalClosed)
                return Result<List<CxpInvoiceInstallmentLegacyDto>>.Failure(
                    "No se puede actualizar la Parcialidad. Perido Contable de la Póliza Cerrado.",
                    "CLOSED_ACCOUNTING_PERIOD");

            var existing = await _context.CxpInvoiceInstallmentLegacyRecords
                .FirstOrDefaultAsync(r => r.CompanyId == request.CompanyId && r.Id == request.Id.Value, ct);
            if (existing is null)
                return Result<List<CxpInvoiceInstallmentLegacyDto>>.Failure("Parcialidad CxP no encontrada.", "NOT_FOUND");

            existing.DeferredAmount = request.DeferredAmount;
            existing.PolicyDateUtc = policyDate;
            existing.DebitAccountId = request.DebitAccountId;
            existing.DebitAccountCode = request.DebitAccountCode.Trim();
            existing.CreditAccountId = request.CreditAccountId;
            existing.CreditAccountCode = request.CreditAccountCode.Trim();
            existing.AccountingPolicyId = (await NextCxpInstallmentPolicyIdAsync(request.CompanyId, ct));
            existing.UpdatedBy = actor;
            existing.UpdatedAtUtc = now;

            await _context.SaveChangesAsync(ct);
            return await QueryCxpInstallmentsLegacyAsync(request.CompanyId, existing.CxpInvoiceId, ct);
        }

        var nextNumber = (await _context.CxpInvoiceInstallmentLegacyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == request.CompanyId && r.CxpInvoiceId == request.CxpInvoiceId)
            .MaxAsync(r => (int?)r.InstallmentNumber, ct) ?? 0) + 1;

        var count = request.IsAutomaticInstallments ? request.NumberOfInstallments : 1;
        var baseAmount = Math.Round(request.DeferredAmount / count, 4, MidpointRounding.AwayFromZero);
        decimal accumulated = 0m;

        for (var i = 0; i < count; i++)
        {
            var amount = (i == count - 1) ? request.DeferredAmount - accumulated : baseAmount;
            accumulated += amount;

            _context.CxpInvoiceInstallmentLegacyRecords.Add(new CxpInvoiceInstallmentLegacyRecord
            {
                CompanyId = request.CompanyId,
                CxpInvoiceId = request.CxpInvoiceId,
                InstallmentNumber = nextNumber + i,
                DeferredAmount = amount,
                PolicyDateUtc = policyDate.AddMonths(i),
                DebitAccountId = request.DebitAccountId,
                DebitAccountCode = request.DebitAccountCode.Trim(),
                CreditAccountId = request.CreditAccountId,
                CreditAccountCode = request.CreditAccountCode.Trim(),
                IsAutomaticInstallments = request.IsAutomaticInstallments,
                NumberOfInstallments = count,
                CreatedBy = actor,
                CreatedAtUtc = now,
                UpdatedBy = actor,
                UpdatedAtUtc = now
            });
        }

        await _context.SaveChangesAsync(ct);
        return await QueryCxpInstallmentsLegacyAsync(request.CompanyId, request.CxpInvoiceId, ct);
    }

    public async Task<Result<CxpInvoiceInstallmentLegacyDto>> GenerateCxpInstallmentPolicyLegacyAsync(
        int companyId,
        int installmentId,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || installmentId <= 0)
            return Result<CxpInvoiceInstallmentLegacyDto>.Failure("CompanyId y InstallmentId son obligatorios.", "VALIDATION_ERROR");

        var record = await _context.CxpInvoiceInstallmentLegacyRecords
            .FirstOrDefaultAsync(r => r.CompanyId == companyId && r.Id == installmentId, ct);
        if (record is null)
            return Result<CxpInvoiceInstallmentLegacyDto>.Failure("Parcialidad CxP no encontrada.", "NOT_FOUND");

        if (record.AccountingPolicyId.HasValue)
            return Result<CxpInvoiceInstallmentLegacyDto>.Failure("La parcialidad ya cuenta con poliza generada.", "ALREADY_HAS_POLICY");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        record.AccountingPolicyId = await NextCxpInstallmentPolicyIdAsync(companyId, ct);
        record.UpdatedBy = actor;
        record.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return Result<CxpInvoiceInstallmentLegacyDto>.Success(MapCxpInstallmentToDto(record));
    }

    public async Task<Result<int>> DeleteCxpInstallmentsLegacyAsync(
        DeleteCxpInvoiceInstallmentsLegacyRequest request,
        CancellationToken ct = default)
    {
        if (request.CompanyId <= 0 || request.CxpInvoiceId <= 0)
            return Result<int>.Failure("CompanyId y CxpInvoiceId son obligatorios.", "VALIDATION_ERROR");

        var distinctIds = request.InstallmentIds?.Where(id => id > 0).Distinct().ToList() ?? new List<int>();
        if (distinctIds.Count == 0)
            return Result<int>.Failure("Debes seleccionar al menos una parcialidad para eliminar.", "EMPTY_DELETE_SELECTION");

        var rows = await _context.CxpInvoiceInstallmentLegacyRecords
            .Where(r => r.CompanyId == request.CompanyId
                && r.CxpInvoiceId == request.CxpInvoiceId
                && distinctIds.Contains(r.Id))
            .ToListAsync(ct);

        if (rows.Count == 0)
            return Result<int>.Failure("No se encontraron parcialidades para eliminar.", "NOT_FOUND");

        var now = DateTime.UtcNow;
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        foreach (var row in rows)
        {
            row.IsDeleted = true;
            row.DeletedAtUtc = now;
            row.DeletedBy = actor;
            row.UpdatedBy = actor;
            row.UpdatedAtUtc = now;
        }

        await _context.SaveChangesAsync(ct);
        return Result<int>.Success(rows.Count);
    }

    private async Task<int> NextCxpInstallmentPolicyIdAsync(int companyId, CancellationToken ct) =>
        (await _context.CxpInvoiceInstallmentLegacyRecords
            .AsNoTracking()
            .Where(r => r.CompanyId == companyId && r.AccountingPolicyId != null)
            .MaxAsync(r => (int?)r.AccountingPolicyId, ct) ?? 10000) + 1;

    private static CxpInvoiceInstallmentLegacyDto MapCxpInstallmentToDto(CxpInvoiceInstallmentLegacyRecord r) => new(
        r.Id, r.CompanyId, r.CxpInvoiceId, r.InstallmentNumber, r.DeferredAmount, r.PolicyDateUtc,
        r.DebitAccountId, r.DebitAccountCode, r.CreditAccountId, r.CreditAccountCode,
        r.IsAutomaticInstallments, r.NumberOfInstallments, r.AccountingPolicyId,
        ShowGeneratePolicyButton: !r.AccountingPolicyId.HasValue,
        ShowPolicyPdfLink: r.AccountingPolicyId.HasValue);
}
